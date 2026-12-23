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
        _provider = TestClient.CreateProvider(ApaczkaOptions.SandboxAddress, AppId, AppSecret);
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private IApaczkaClient Client => _provider.GetRequiredService<IApaczkaClient>();

    public ValueTask DisposeAsync() => _provider?.DisposeAsync() ?? ValueTask.CompletedTask;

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
        await using var provider = TestClient.CreateProvider(ApaczkaOptions.SandboxAddress, AppId, "wrong");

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
        var valuation = await Client.ValuateOrderAsync(TestClient.CreateOrder(serviceId: null), Token);
        var service = structure.Services.First(candidate =>
            candidate is { Supplier: "DHL", DoorToDoor: true, PickupCourier: not CourierPickup.Required } &&
            valuation.PriceTable.ContainsKey(candidate.ServiceId));

        var created = await Client.SendOrderAsync(TestClient.CreateOrder(service.ServiceId), Token);
        try
        {
            var order = await Client.GetOrderAsync(created.Id, Token);
            var orders = await Client.GetOrdersAsync(limit: 5, cancellationToken: Token);
            var waybill = await Client.GetWaybillAsync(created.Id, Token);
            var turnIn = await Client.GetTurnInAsync([created.Id], Token);

            var price = valuation.PriceTable[service.ServiceId];
            order.Price.Should().Be(price.Price);
            order.PriceGross.Should().Be(price.PriceGross);
            order.Shipments.Should().ContainSingle()
                .Which.PriceVat.Should().BeInRange(100, order.PriceGross!.Value);
            orders.Should().Contain(listed => listed.Id == created.Id);
            waybill.Content.Should().NotBeEmpty();
            turnIn.Should().NotBeEmpty();
        }
        finally
        {
            await Client.CancelOrderAsync(created.Id, CancellationToken.None);
        }

        (await Client.GetOrderAsync(created.Id, Token)).Status.Should().Be("CANCELLED");
    }
}
