using System.Globalization;
using BeerSolutions.Apaczka.Requests;
using Microsoft.Extensions.Time.Testing;

namespace BeerSolutions.Apaczka.Tests;

public sealed class ApaczkaClientRequestTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1700000000);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public static TheoryData<string, string, Func<IApaczkaClient, Task>> Endpoints => new()
    {
        { "service_structure/", "{}", client => client.GetServiceStructureAsync(Token) },
        { "points/INPOST/", "{}", client => client.GetPointsAsync("INPOST", cancellationToken: Token) },
        { "points/INPOST/", """{"country_code":"PL","subtype":"parcel_locker"}""", client => client.GetPointsAsync("INPOST", "PL", "parcel_locker", Token) },
        { "orders/", """{"page":2,"limit":10}""", client => client.GetOrdersAsync(2, 10, Token) },
        { "order/123/", "{}", client => client.GetOrderAsync(123, Token) },
        { "cancel_order/123/", "{}", client => client.CancelOrderAsync(123, Token) },
        { "dispatch_code/123/", "{}", client => client.GetDispatchCodeAsync(123, Token) },
        { "waybill/123/", "{}", client => client.GetWaybillAsync(123, Token) },
        { "turn_in/", """{"order_ids":[1,2]}""", client => client.GetTurnInAsync([1, 2], Token) },
        { "tracking/WB-123/", "{}", client => client.GetTrackingAsync("WB-123", Token) },
        { "pickup_hours/", """{"postal_code":"05-500","service_id":65}""", client => client.GetPickupHoursAsync("05-500", 65, Token) },
        { "pickup_hours/", """{"postal_code":"05-500"}""", client => client.GetPickupHoursAsync("05-500", cancellationToken: Token) },
        { "me/", "{}", client => client.GetMeAsync(Token) },
        { "check_data/", """{"vat_id":"1234567890"}""", client => client.ValidateVatIdAsync("1234567890", Token) },
        {
            "customer_register/",
            """{"customer":{"login":"l","email":"e","password":"p","phone":"1","company_name":"c"}}""",
            client => client.RegisterCustomerAsync(new CustomerRegistration { Login = "l", Email = "e", Password = "p", Phone = "1", CompanyName = "c" }, Token)
        },
    };

    [Theory]
    [MemberData(nameof(Endpoints), DisableDiscoveryEnumeration = true)]
    public async Task Call_AnyEndpoint_PostsSignedRequest(string route, string payload, Func<IApaczkaClient, Task> call)
    {
        var handler = StubHttpHandler.Returning("""{"status":400,"message":"","response":null}""");
        var client = ClientFactory.Create(handler, new FakeTimeProvider(Now));

        await client.Invoking(call).Should().ThrowAsync<ApaczkaApiException>();

        var request = handler.Requests.Should().ContainSingle().Subject;
        request.Method.Should().Be(HttpMethod.Post);
        request.Url.Should().Be("https://api.example.com/api/v2/" + route);
        request.Payload.Should().Be(payload);
        request.Form["app_id"].Should().Be("test_app_id");
        request.Form["expires"].Should().Be("1700000600");
        request.Form["signature"].Should().Be(
            ApaczkaSignature.ForRequest("test_app_id", "test_app_secret", route, payload, 1700000600));
    }

    [Theory]
    [InlineData(ParcelType.Letter, "LIST")]
    [InlineData(ParcelType.Package, "PACZKA")]
    [InlineData(ParcelType.EuroPallet, "PALETA")]
    [InlineData(ParcelType.HalfPallet, "POLPALETA")]
    [InlineData(ParcelType.QuarterPallet, "PALETA_60X40")]
    [InlineData(ParcelType.IndustrialPallet, "PALETA_PRZEMYSLOWA")]
    [InlineData(ParcelType.IndustrialPalletB, "PALETA_PRZEMYSLOWA_B")]
    public async Task SendOrderAsync_ParcelType_SendsApiCode(ParcelType type, string code)
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));
        var order = new Order
        {
            ServiceId = 65,
            Address = new OrderAddresses { Sender = Orders.Address("Sender"), Receiver = Orders.Address("Receiver") },
            Parcels = [new Parcel { Type = type, Length = 30, Width = 20, Height = 10, Weight = 1.5m }],
        };

        await ClientFactory.Create(handler).SendOrderAsync(order, Token);

        handler.Requests.Single().Payload.Should().Contain($"\"shipment_type_code\":\"{code}\"");
    }

    [Fact]
    public async Task SendOrderAsync_MinimalOrder_OmitsUnsetFields()
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));

        await ClientFactory.Create(handler).SendOrderAsync(Orders.Minimal(), Token);

        handler.Requests.Single().Payload.Should().Be(
            """
            {"order":{"service_id":65,"address":{
            "sender":{"name":"Sender","line1":"ul. Testowa 1","postal_code":"00-001","city":"Warszawa","country_code":"PL"},
            "receiver":{"name":"Receiver","line1":"ul. Testowa 1","postal_code":"00-001","city":"Warszawa","country_code":"PL"}},
            "shipment":[{"dimension1":30,"dimension2":20,"dimension3":10,"weight":1.5,"is_nstd":0}]}}
            """.ReplaceLineEndings(""));
    }

    [Fact]
    public async Task SendOrderAsync_CashOnDeliveryWithPickup_WritesApiFormats()
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));
        var minimal = Orders.Minimal();
        var order = new Order
        {
            ServiceId = 65,
            Address = minimal.Address,
            Parcels = [],
            Pickup = new Pickup
            {
                Type = PickupType.Courier,
                Date = new DateOnly(2026, 7, 21),
                HoursFrom = new TimeOnly(9, 0),
                HoursTo = new TimeOnly(15, 30),
            },
            Notifications = new Notifications { Sent = new NotificationChannels { ReceiverEmail = true } },
            CashOnDelivery = new CashOnDelivery { Amount = 10000, Currency = "PLN", BankAccount = "00" },
            Options = new Dictionary<int, int> { [31] = 1 },
            ShipmentValue = 20000,
            IsZebra = true,
            PushTrackingUrl = new Uri("https://example.com/hook"),
        };

        await ClientFactory.Create(handler).SendOrderAsync(order, Token);

        handler.Requests.Single().Payload.Should().EndWith(
            """
            "shipment":[],
            "pickup":{"type":"COURIER","date":"2026-07-21","hours_from":"09:00","hours_to":"15:30"},
            "notification":{"sent":{"isReceiverEmail":true,"isReceiverSms":false,"isSenderEmail":false,"isSenderSms":false}},
            "cod":{"amount":10000,"currency":"PLN","bankaccount":"00"},
            "option":{"31":1},"shipment_value":20000,"is_zebra":true,"push_tracking_url":"https://example.com/hook"}}
            """.ReplaceLineEndings(""));
    }

    [Fact]
    public async Task SendOrderAsync_CustomsDeclaration_WritesApiFormats()
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));
        var item = new CustomsItem
        {
            Name = "Mug",
            Description = "Ceramic mug",
            MadeIn = "PL",
            UnitType = CustomsUnitType.Piece,
            UnitPrice = 2500,
            UnitWeight = 0.4m,
            Quantity = 2,
            HsCode = "691110",
        };
        var order = new Order
        {
            ServiceId = 65,
            Address = Orders.Minimal().Address,
            Parcels = [new Parcel { Length = 1, Width = 2, Height = 3, Weight = 1, IsNonStandard = true, CustomsItems = [item] }],
            Customs = new Customs
            {
                ContentType = CustomsContentType.PassiveProcessing,
                EoriNumber = "PL1",
                InvoiceSource = CustomsInvoiceSource.Uploaded,
                DocumentsForm = CustomsDocumentsForm.Electronic,
                Documents = new Dictionary<string, CustomsDocument>
                {
                    [CustomsDocumentKind.ProformaInvoice] = new() { Content = "pdf"u8.ToArray(), FileName = "a.pdf" },
                },
            },
        };

        await ClientFactory.Create(handler).SendOrderAsync(order, Token);

        handler.Requests.Single().Payload.Should().EndWith(
            """
            "shipment":[{"dimension1":1,"dimension2":2,"dimension3":3,"weight":1,"is_nstd":1,
            "customs_data":[{"name":"Mug","description":"Ceramic mug","made_in":"PL","unit_type":"PCS","unit_price":2500,"unit_weight":0.4,"quantity":2,"hs_code":"691110"}]}],
            "customs":{"content_type":"PASSIVE_PROCESSING","EORI_number":"PL1","invoice_source":0,"documents_form":"ELECTRONIC",
            "documents":{"invoice_proforma":{"base64":"cGRm","fileName":"a.pdf"}}}}}
            """.ReplaceLineEndings(""));
    }

    [Fact]
    public async Task ValuateOrderAsync_NoServiceId_AsksForEveryService()
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"price_table":[]}"""));

        await ClientFactory.Create(handler).ValuateOrderAsync(Orders.Minimal(serviceId: null), Token);

        var request = handler.Requests.Single();
        request.Url.Should().EndWith("/order_valuation/");
        request.Payload.Should().StartWith("""{"order":{"address":""");
    }

    [Fact]
    public async Task SendOrderAsync_NoServiceId_ThrowsBeforeSending()
    {
        var handler = StubHttpHandler.Returning("");
        var client = ClientFactory.Create(handler);

        await client.Invoking(c => c.SendOrderAsync(Orders.Minimal(serviceId: null), Token))
            .Should().ThrowAsync<ArgumentException>();

        handler.Requests.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 26)]
    public async Task GetOrdersAsync_PagingOutOfRange_Throws(int page, int limit)
    {
        var client = ClientFactory.Create(StubHttpHandler.Returning(""));

        await client.Invoking(c => c.GetOrdersAsync(page, limit, Token))
            .Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData("a/b")]
    [InlineData("..")]
    [InlineData("a b")]
    [InlineData("ż")]
    [InlineData("a%2Fb")]
    [InlineData("a?b")]
    public async Task GetTrackingAsync_UnsafeWaybill_ThrowsWithoutQuotingIt(string waybillNumber)
    {
        var handler = StubHttpHandler.Returning("");
        var client = ClientFactory.Create(handler);

        var assertion = await client.Invoking(c => c.GetTrackingAsync(waybillNumber, Token))
            .Should().ThrowAsync<ArgumentException>();

        assertion.Which.Message.Should().NotContain($"{waybillNumber}'");
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task SendOrderAsync_CustomsAttachedDocument_WritesApiFormats()
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));
        var order = new Order
        {
            ServiceId = 71,
            Address = Orders.Minimal().Address,
            Parcels =
            [
                new Parcel
                {
                    Length = 1,
                    Width = 2,
                    Height = 3,
                    Weight = 1,
                    CustomsAttachedDocuments = [new CustomsAttachedDocument { Number = "FV/1/2026" }],
                },
            ],
            CustomsContentType = CustomsContentType.Sale,
        };

        await ClientFactory.Create(handler).SendOrderAsync(order, Token);

        handler.Requests.Single().Payload.Should().EndWith(
            """
            "is_nstd":0,"customs_attached_documents":[{"type":"INVOICE","number":"FV/1/2026"}]}],"customs_content_type":"SALE"}}
            """);
    }

    [Fact]
    public async Task Call_CommaDecimalCulture_WritesInvariantNumbers()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pl-PL");
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"price_table":[]}"""));

        await ClientFactory.Create(handler).ValuateOrderAsync(Orders.Minimal(), Token);

        handler.Requests.Single().Payload.Should().Contain("\"weight\":1.5");
    }
}
