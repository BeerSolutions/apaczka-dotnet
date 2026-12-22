using BeerSolutions.Apaczka.Requests;
using BeerSolutions.Apaczka.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace BeerSolutions.Apaczka.IntegrationTests;

public sealed class SandboxTests : IAsyncDisposable
{
    private static readonly string? AppId = Environment.GetEnvironmentVariable("APACZKA_SANDBOX_APP_ID");
    private static readonly string? AppSecret = Environment.GetEnvironmentVariable("APACZKA_SANDBOX_APP_SECRET");

    private readonly ServiceProvider _provider;

    public SandboxTests()
    {
        Assert.SkipWhen(
            string.IsNullOrEmpty(AppId) || string.IsNullOrEmpty(AppSecret),
            "APACZKA_SANDBOX_APP_ID and APACZKA_SANDBOX_APP_SECRET are not set.");
        _provider = CreateProvider(AppSecret);
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private IApaczkaClient Client => _provider.GetRequiredService<IApaczkaClient>();

    public ValueTask DisposeAsync() => _provider.DisposeAsync();

    [Fact]
    public async Task GetServiceStructureAsync_SandboxAccount_ReturnsServices()
    {
        var structure = await Client.GetServiceStructureAsync(Token);

        structure.Services.Should().NotBeEmpty().And.OnlyContain(service => service.ServiceId > 0);
        structure.PackageTypes.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetServiceStructureAsync_WrongSecret_ThrowsApiException()
    {
        await using var provider = CreateProvider("wrong");

        await provider.GetRequiredService<IApaczkaClient>()
            .Invoking(client => client.GetServiceStructureAsync(Token))
            .Should().ThrowAsync<ApaczkaApiException>();
    }

    [Fact]
    public async Task GetOrdersAsync_FirstPage_RespectsLimit()
    {
        var orders = await Client.GetOrdersAsync(limit: 5, cancellationToken: Token);

        orders.Count.Should().BeLessThanOrEqualTo(5);
    }

    [Fact]
    public async Task SendOrderAsync_DropOffShipment_CanBeReadAndCancelled()
    {
        var structure = await Client.GetServiceStructureAsync(Token);
        var valuation = await Client.ValuateOrderAsync(CreateOrder(serviceId: null), Token);
        var service = structure.Services.First(candidate =>
            candidate is { DoorToDoor: true, PickupCourier: not CourierPickup.Required } &&
            valuation.PriceTable.ContainsKey(candidate.ServiceId));

        var created = await Client.SendOrderAsync(CreateOrder(service.ServiceId), Token);
        try
        {
            var order = await Client.GetOrderAsync(created.Id, Token);
            var waybill = await Client.GetWaybillAsync(created.Id, Token);

            order.PriceGross.Should().Be(valuation.PriceTable[service.ServiceId].PriceGross);
            waybill.Content.IsEmpty.Should().BeFalse();
        }
        finally
        {
            await Client.CancelOrderAsync(created.Id, CancellationToken.None);
        }
    }

    private static ServiceProvider CreateProvider(string? appSecret)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApaczka(options =>
        {
            options.AppId = AppId ?? "";
            options.AppSecret = appSecret ?? "";
            options.BaseAddress = ApaczkaOptions.SandboxAddress;
        });
        return services.BuildServiceProvider();
    }

    private static Order CreateOrder(int? serviceId) => new()
    {
        ServiceId = serviceId,
        Address = new OrderAddresses { Sender = CreateAddress("Test Sender"), Receiver = CreateAddress("Test Receiver") },
        Parcels =
        [
            new Parcel { ShipmentTypeCode = "PACZKA", Length = 30, Width = 20, Height = 10, Weight = 1, Content = "Test" },
        ],
        Pickup = new Pickup { Type = PickupType.Self },
        ShipmentValue = 1000,
        Content = "Test",
    };

    private static Address CreateAddress(string name) => new()
    {
        Name = name,
        ContactPerson = "Test Person",
        Email = "test@example.com",
        Phone = "500000000",
        Line1 = "ul. Marszałkowska 1",
        PostalCode = "00-624",
        City = "Warszawa",
        CountryCode = "PL",
    };
}
