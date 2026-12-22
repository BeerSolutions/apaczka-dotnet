using BeerSolutions.Apaczka.Requests;

namespace BeerSolutions.Apaczka.Tests;

internal static class Orders
{
    public static Order Minimal(int? serviceId = 65) => new()
    {
        ServiceId = serviceId,
        Address = new OrderAddresses { Sender = Address("Sender"), Receiver = Address("Receiver") },
        Parcels = [new Parcel { Length = 30, Width = 20, Height = 10, Weight = 1.5m }],
    };

    public static Address Address(string name) => new()
    {
        Name = name,
        Line1 = "ul. Testowa 1",
        PostalCode = "00-001",
        City = "Warszawa",
        CountryCode = "PL",
    };
}
