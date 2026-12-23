using BeerSolutions.Apaczka.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace BeerSolutions.Apaczka.IntegrationTests;

internal static class TestClient
{
    public static ServiceProvider CreateProvider(Uri baseAddress, string? appId, string? appSecret)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApaczka(options =>
        {
            options.AppId = appId ?? "";
            options.AppSecret = appSecret ?? "";
            options.BaseAddress = baseAddress;
        });
        return services.BuildServiceProvider();
    }

    public static Order CreateOrder(
        int? serviceId,
        Parcel? parcel = null,
        CashOnDelivery? cashOnDelivery = null,
        IReadOnlyDictionary<int, int>? options = null,
        string? senderPoint = null,
        string? receiverPoint = null) => new()
    {
        ServiceId = serviceId,
        Address = new OrderAddresses
        {
            Sender = CreateAddress("Test Sender", senderPoint),
            Receiver = CreateAddress("Test Receiver", receiverPoint),
        },
        Parcels =
        [
            parcel ?? new Parcel { Type = ParcelType.Package, Length = 30, Width = 20, Height = 10, Weight = 1, Content = "Test" },
        ],
        Pickup = new Pickup { Type = PickupType.Self },
        ShipmentValue = 1000,
        CashOnDelivery = cashOnDelivery,
        Options = options,
        Content = "Test",
    };

    private static Address CreateAddress(string name, string? point) => new()
    {
        Name = name,
        ContactPerson = "Test Person",
        Email = "test@example.com",
        Phone = "500000000",
        Line1 = "ul. Marszałkowska 1",
        PostalCode = "00-624",
        City = "Warszawa",
        CountryCode = "PL",
        ForeignAddressId = point,
    };
}
