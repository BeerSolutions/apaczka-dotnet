using BeerSolutions.Apaczka.Responses;

namespace BeerSolutions.Apaczka.Tests;

public sealed class ApaczkaClientResponseTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetServiceStructureAsync_DocumentedShape_ReadsServicesAndDictionaries()
    {
        var client = ClientFactory.Responding(
            """
            {
              "services": [{
                "service_id": "21", "name": "DPD Kurier", "delivery_time": "do 12:00", "supplier": "DPD", "domestic": "1", "pickup_courier": "2",
                "door_to_door": "1", "door_to_point": "0", "point_to_point": 0, "point_to_door": "1", "new_field": "x"
              }],
              "options": {"31": {"type": "bool", "name": "Return", "desc": "Returned documents"}},
              "package_type": {"PACZKA": {"type": "PACZKA", "desc": "Parcel"}},
              "points_type": ["INPOST", "DPD"],
              "pickup_type": {"SELF": {"type": "SELF", "desc": "Drop-off"}},
              "unit_type": []
            }
            """);

        var structure = await client.GetServiceStructureAsync(Token);

        var service = structure.Services.Should().ContainSingle().Subject;
        service.ServiceId.Should().Be(21);
        service.DeliveryTime.Should().Be("do 12:00");
        service.Domestic.Should().BeTrue();
        service.PickupCourier.Should().Be(CourierPickup.Required);
        service.DoorToPoint.Should().BeFalse();
        service.PointToDoor.Should().BeTrue();
        service.AdditionalData.Should().ContainKey("new_field");
        structure.Options["31"].Description.Should().Be("Returned documents");
        structure.PackageTypes["PACZKA"].Description.Should().Be("Parcel");
        structure.PointTypes.Should().Equal("INPOST", "DPD");
        structure.UnitTypes.Should().BeEmpty();
    }

    [Fact]
    public async Task GetServiceStructureAsync_ServicesKeyedById_ReadsServices()
    {
        var client = ClientFactory.Responding(
            """
            {"services":{"41":{"id":41,"name":"InPost Paczkomat","supplier":"INPOST"}},
            "options":[],"package_type":[],"points_type":[],"pickup_type":[],"unit_type":[]}
            """);

        var structure = await client.GetServiceStructureAsync(Token);

        var service = structure.Services.Should().ContainSingle().Subject;
        service.ServiceId.Should().Be(41);
        service.Name.Should().Be("InPost Paczkomat");
    }

    [Fact]
    public async Task GetPointsAsync_PointsKeyedByIndex_ReadsPoints()
    {
        var client = ClientFactory.Responding(
            """
            {"points":{"1":{"type":"INPOST","subtype":"parcel_locker","name":"WAW01M","foreign_address_id":"WAW01M",
            "address":{"line1":"Marszalkowska 1","city":"Warszawa","longitude":"21.011","latitude":"52.221"},
            "image_url":"","open_hours":"24/7","option_cod":true,"option_send":true,"option_deliver":false,"distance":0}}}
            """);

        var points = await client.GetPointsAsync("INPOST", cancellationToken: Token);

        var point = points.Should().ContainSingle().Subject;
        point.ForeignAddressId.Should().Be("WAW01M");
        point.Address!.Latitude.Should().Be(52.221m);
        point.Address.Longitude.Should().Be(21.011m);
        point.OpenHours!.Value.GetString().Should().Be("24/7");
        point.SupportsCashOnDelivery.Should().BeTrue();
        point.SupportsDelivery.Should().BeFalse();
    }

    [Fact]
    public async Task GetPointsAsync_PointsAsListWithEmptyAddress_ReadsPoints()
    {
        var client = ClientFactory.Responding(
            """
            {"points":[{"type":"PACZKOMAT","subtype":"","name":"Punkt Krakow","foreign_address_id":"KRA01","address":[],
            "image_url":null,"open_hours":null,"option_cod":false,"option_send":true,"option_deliver":true,"additional_info":"","distance":0}]}
            """);

        var points = await client.GetPointsAsync("INPOST", cancellationToken: Token);

        var point = points.Should().ContainSingle().Subject;
        point.Name.Should().Be("Punkt Krakow");
        point.Address.Should().BeNull();
        point.OpenHours.Should().BeNull();
    }

    [Fact]
    public async Task ValuateOrderAsync_PriceTable_IsKeyedByServiceId()
    {
        var client = ClientFactory.Responding(
            """
            {"price_table":{"65":{"price":992,"price_gross":1220},
            "41":{"price":1500,"price_gross":1845,"options":[{"option_id":31,"name":"Return","price":100,"price_gross":123}],"shipments":[{"price":1400,"price_gross":1722}]}}}
            """);

        var valuation = await client.ValuateOrderAsync(Orders.Minimal(serviceId: null), Token);

        valuation.PriceTable.Keys.Should().BeEquivalentTo([65, 41]);
        valuation.PriceTable[65].PriceGross.Should().Be(1220);
        valuation.PriceTable[65].Options.Should().BeEmpty();
        valuation.PriceTable[41].Options.Single().OptionId.Should().Be("31");
        valuation.PriceTable[41].Shipments.Single().Price.Should().Be(1400);
    }

    [Fact]
    public async Task SendOrderAsync_CreatedOrder_ReadsOrder()
    {
        var client = ClientFactory.Responding(
            """
            {"order":{"id":467840212,"service_id":65,"service_name":"DPD Classic","waybill_number":"0000000012345","pickup_number":null,
            "status":"NEW","shipments_count":1,"content":"Elektronika","receiver":{"name":"Receiver","city":"Warszawa"},
            "created":"2026-07-20 14:30:00","delivered":null,"externalId":false,"supplier":"DPD"}}
            """);

        var order = await client.SendOrderAsync(Orders.Minimal(), Token);

        order.Id.Should().Be(467840212);
        order.WaybillNumber.Should().Be("0000000012345");
        order.Receiver!.City.Should().Be("Warszawa");
        order.Created.Should().Be(new DateTime(2026, 7, 20, 14, 30, 0, DateTimeKind.Unspecified));
        order.Delivered.Should().BeNull();
        order.ExternalId.Should().BeNull();
        order.Shipments.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrderAsync_AmountsInZlotys_ReadsGrosze()
    {
        var client = ClientFactory.Responding(
            """
            {"order":{"id":467840212,"pickup":{"type":"SELF"},"shipments":[{"shipment_type_code":"PACZKA","weight":1.5,"weight_billable":2,
            "length":10,"width":10,"height":10,"is_nstd":0,"price":"9.92","price_vat":"2.28","price_gross":"12.20"}],
            "price":"9.92","price_var":"2.28","price_gross":"12.20","cod":"100.00","cod_currency":"PLN","declaration_value":false}}
            """);

        var order = await client.GetOrderAsync(467840212, Token);

        order.Price.Should().Be(992);
        order.PriceVat.Should().Be(228);
        order.PriceGross.Should().Be(1220);
        order.CashOnDelivery.Should().Be(10000);
        order.DeclarationValue.Should().BeNull();
        order.Pickup!.Type.Should().Be("SELF");
        var shipment = order.Shipments.Should().ContainSingle().Subject;
        shipment.Weight.Should().Be(1.5m);
        shipment.PriceVat.Should().Be(228);
        shipment.PriceGross.Should().Be(1220);
        shipment.IsNonStandard.Should().BeFalse();
    }

    [Fact]
    public async Task GetOrderAsync_AmountsInGroszeAndEmptyAddresses_ReadsOrder()
    {
        var client = ClientFactory.Responding(
            """
            {"order":{"id":123,"supplier":"DPD","service_id":41,"service_name":"DPD Classic","waybill_number":"WB123",
            "pickup":{"type":"BOX_MACHINE","date":"","hours_from":"","hours_to":"","address_id":null},"pickup_number":null,
            "status":"new","shipments_count":1,"shipments":[{"shipment_type_code":"PACZKA","price":"1429","price_vat":23,"price_gross":"1758"}],
            "content":"Documents","comment":"","sender":[],"receiver":[],
            "created":"2024-01-15 10:00:00","delivered":null,"price":1500,"price_var":23,"price_gross":1845,
            "cod":false,"cod_currency":null,"declaration_value":false,"externalId":null}}
            """);

        var order = await client.GetOrderAsync(123, Token);

        order.Price.Should().Be(1500);
        order.PriceVat.Should().Be(345);
        order.Shipments.Should().ContainSingle().Which.PriceVat.Should().Be(329);
        order.PriceGross.Should().Be(1845);
        order.CashOnDelivery.Should().BeNull();
        order.Sender.Should().BeNull();
        order.Receiver.Should().BeNull();
        order.Pickup!.Type.Should().Be("BOX_MACHINE");
    }

    [Fact]
    public async Task GetOrdersAsync_DateWithoutTime_ReadsOrders()
    {
        var client = ClientFactory.Responding(
            """
            {"orders":[{"id":1,"receiver":[],"created":"2024-01-15","externalId":"A-1"},{"id":2,"created":"0000-00-00 00:00:00","externalId":17}]}
            """);

        var orders = await client.GetOrdersAsync(cancellationToken: Token);

        orders.Select(order => order.Id).Should().Equal(1, 2);
        orders.Select(order => order.ExternalId).Should().Equal("A-1", "17");
        orders[0].Created.Should().Be(new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Unspecified));
        orders[1].Created.Should().BeNull();
    }

    [Fact]
    public async Task CancelOrderAsync_EmptyArrayResponse_Completes()
    {
        var client = ClientFactory.Responding("[]");

        await client.Invoking(c => c.CancelOrderAsync(789, Token)).Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("\"ABC-XYZ-001\"", "ABC-XYZ-001")]
    [InlineData("null", null)]
    [InlineData("\"\"", null)]
    public async Task GetDispatchCodeAsync_OptionalCode_ReturnsIt(string json, string? expected)
    {
        var client = ClientFactory.Responding($$"""{"order_id":123,"dispatch_code":{{json}}}""");

        var code = await client.GetDispatchCodeAsync(123, Token);

        code.Should().Be(expected);
    }

    [Fact]
    public async Task GetWaybillAsync_Base64Document_IsDecoded()
    {
        var client = ClientFactory.Responding("""{"waybill":"JVBERi0=","type":"pdf"}""");

        var waybill = await client.GetWaybillAsync(123, Token);

        waybill.Content.Should().Equal("%PDF-"u8.ToArray());
        waybill.Type.Should().Be("pdf");
    }

    [Fact]
    public async Task GetWaybillAsync_CustomType_ReturnsEmptyContent()
    {
        var client = ClientFactory.Responding("""{"waybill":"","type":"custom"}""");

        var waybill = await client.GetWaybillAsync(123, Token);

        waybill.Content.Should().BeEmpty();
        waybill.Type.Should().Be("custom");
    }

    [Fact]
    public async Task GetTurnInAsync_Base64Document_IsDecoded()
    {
        var client = ClientFactory.Responding("""{"turn_in":"JVBERi0="}""");

        var document = await client.GetTurnInAsync([1, 2], Token);

        document.Should().Equal("%PDF-"u8.ToArray());
    }

    [Theory]
    [InlineData("null")]
    [InlineData("\"\"")]
    public async Task GetDocument_Missing_ThrowsResponseException(string json)
    {
        var client = ClientFactory.Responding($$"""{"waybill":{{json}},"turn_in":{{json}}}""");

        await client.Invoking(c => c.GetWaybillAsync(123, Token)).Should().ThrowAsync<ApaczkaResponseException>();
        await client.Invoking(c => c.GetTurnInAsync([1], Token)).Should().ThrowAsync<ApaczkaResponseException>();
    }

    [Theory]
    [InlineData("2026-07-21T10:15:00+02:00")]
    [InlineData("2026-07-21T08:15:00+00:00")]
    [InlineData("2026-07-21 08:15:00")]
    public async Task GetTrackingAsync_AnyTimestampFormat_ReadsUtc(string updatedAt)
    {
        var client = ClientFactory.Responding(
            $$"""
            {"data":[{"status":"IN_TRANSIT","status_original":"Przesyłka w drodze","description":"","place":"Warszawa","updated_at":"{{updatedAt}}"}],"service":"DPD"}
            """);

        var tracking = await client.GetTrackingAsync("WB123", Token);

        tracking.Service.Should().Be("DPD");
        var trackingEvent = tracking.Events.Should().ContainSingle().Subject;
        trackingEvent.Status.Should().Be(TrackingStatus.InTransit);
        trackingEvent.CarrierStatus.Should().Be("Przesyłka w drodze");
        trackingEvent.UpdatedAt.Should().Be(new DateTimeOffset(2026, 7, 21, 8, 15, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task GetPickupHoursAsync_HoursKeyedByDate_ReadsDays()
    {
        var client = ClientFactory.Responding(
            """
            {"postal_code":"05-500","hours":{"2026-07-21":{"date":"2026-07-21","services":[
            {"service":"DPD","timefrom":"09:00","timeto":"17:30","interval":"3"},
            {"service":"UPS","timefrom":"08:00","timeto":"16:00","interval":6.5},
            {"service":"FEDEX","timefrom":"","timeto":null}]},
            "2026-07-22":{"date":"2026-07-22","services":[]}}}
            """);

        var hours = await client.GetPickupHoursAsync("05-500", cancellationToken: Token);

        hours.Days.Select(day => day.Date).Should().Equal(new DateOnly(2026, 7, 21), new DateOnly(2026, 7, 22));
        hours.Days[0].Services.Should().BeEquivalentTo(
        [
            new PickupWindow { Service = "DPD", From = new TimeOnly(9, 0), To = new TimeOnly(17, 30), Interval = 3 },
            new PickupWindow { Service = "UPS", From = new TimeOnly(8, 0), To = new TimeOnly(16, 0), Interval = 6.5m },
            new PickupWindow { Service = "FEDEX" },
        ]);
        hours.Days[1].Services.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrdersAsync_NoOrders_ReturnsEmptyList()
    {
        var client = ClientFactory.Create(
            StubHttpHandler.Returning("""{"status":200,"message":"There is no orders.","response":[]}"""));

        var orders = await client.GetOrdersAsync(cancellationToken: Token);

        orders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPointsAsync_NoPoints_ReturnsEmptyList()
    {
        var points = await ClientFactory.Responding("""{"points":[]}""").GetPointsAsync("INPOST", "ZZ", cancellationToken: Token);

        points.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPointsAsync_MissingCoordinates_ReadsPoint()
    {
        var client = ClientFactory.Responding(
            """
            {"points":{"7":{"type":"UPS","subtype":null,"name":"Shop","foreign_address_id":"U1",
            "address":{"line1":"Testowa 1","line2":null,"house_number":null,"postal_code":"51354","longitude":null,"latitude":null},
            "image_url":null,"open_hours":{"mon":[["08:00","12:00"],["13:00","17:00"]]},
            "option_cod":false,"option_send":true,"option_deliver":true,"additional_info":"","distance":0}}}
            """);

        var points = await client.GetPointsAsync("UPS", cancellationToken: Token);

        var point = points.Should().ContainSingle().Subject;
        point.Subtype.Should().BeNull();
        point.Address!.Latitude.Should().BeNull();
        point.OpenHours!.Value.GetProperty("mon").GetArrayLength().Should().Be(2);
    }

    [Fact]
    public async Task GetMeAsync_FullProfile_ReadsEverySection()
    {
        var client = ClientFactory.Responding(
            """
            {"account":{"company_name":"Test","customer_id":7,"is_company":1,"fax":null,"contact_code":"0123","nip":"0000000000",
            "market":{"id":"1","domain":"example.pl","country":"PL"},"payment_type":"PREPAID","sub_account":"0","payment_time_in_days":14},
            "user":{"id":8,"login":"test","person_name":"Jan Testowy","is_main_user":1},
            "balance_summary":{"balance":0,"costs":"12.50","disputed_amount":0,"balance_with_disputed_amount":0,"saldo":-5},
            "correspondence_address":{"street":"Testowa","house_number":"1","contact_person":"Jan Testowy"},
            "invoice_address":{"city":"Warszawa","email":"invoice@example.pl"},
            "default_sender_address":{"address_book_id":9,"alias":"Magazyn","state_code":null,"sender_default":1},
            "default_package":{"shipment_type_code":"PACZKA","length":10,"width":20,"height":30,"weight":1.5,"is_nstd":0,"shipment_value":null,"pickup_type":"SELF"}}
            """);

        var me = await client.GetMeAsync(Token);

        me.Account!.CustomerId.Should().Be(7);
        me.Account.IsCompany.Should().BeTrue();
        me.Account.ContactCode.Should().Be("0123");
        me.Account.Market!.Domain.Should().Be("example.pl");
        me.User!.IsMainUser.Should().BeTrue();
        me.Balance!.Costs.Should().Be(12.5m);
        me.Balance.Saldo.Should().Be(-5);
        me.CorrespondenceAddress!.HouseNumber.Should().Be("1");
        me.InvoiceAddress!.Email.Should().Be("invoice@example.pl");
        me.DefaultSenderAddress!.IsDefault.Should().BeTrue();
        me.DefaultPackage!.Weight.Should().Be(1.5m);
        me.DefaultPackage.IsNonStandard.Should().BeFalse();
    }

    [Fact]
    public async Task GetMeAsync_MissingAndEmptySections_ReadsNulls()
    {
        var client = ClientFactory.Responding("""{"account":{"customer_id":7,"market":[]},"default_package":[]}""");

        var me = await client.GetMeAsync(Token);

        me.Account!.Market.Should().BeNull();
        me.User.Should().BeNull();
        me.DefaultPackage.Should().BeNull();
    }

    [Fact]
    public async Task RegisterCustomerAsync_NewAccount_ReturnsCredentials()
    {
        var client = ClientFactory.Responding("""{"app_id":"new_id","app_secret":"new_secret"}""");

        var customer = await client.RegisterCustomerAsync(
            new() { Login = "l", Email = "e", Password = "p", Phone = "1" },
            Token);

        customer.AppId.Should().Be("new_id");
        customer.AppSecret.Should().Be("new_secret");
    }
}
