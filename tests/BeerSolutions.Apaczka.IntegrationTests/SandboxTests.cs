using BeerSolutions.Apaczka.Requests;
using BeerSolutions.Apaczka.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace BeerSolutions.Apaczka.IntegrationTests;

public sealed class SandboxTests : IAsyncDisposable
{
    private const int DocumentReturn = 11;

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
        var serviceId = await FindDhlServiceAsync();
        var price = await ValuateAsync(TestClient.CreateOrder(serviceId));

        var created = await Client.SendOrderAsync(TestClient.CreateOrder(serviceId), Token);
        try
        {
            var order = await Client.GetOrderAsync(created.Id, Token);
            var orders = await Client.GetOrdersAsync(limit: 5, cancellationToken: Token);
            var waybill = await Client.GetWaybillAsync(created.Id, Token);
            var turnIn = await Client.GetTurnInAsync([created.Id], Token);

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

    [Fact]
    public async Task SendOrderAsync_CashOnDelivery_IsRegistered()
    {
        var cashOnDelivery = new CashOnDelivery { Amount = 1000, Currency = "PLN", BankAccount = "61109010140000071219812874" };

        var order = await SendAndCancelAsync(
            TestClient.CreateOrder(await FindDhlServiceAsync(), cashOnDelivery: cashOnDelivery));

        order.CashOnDelivery.Should().Be(1000);
    }

    [Fact]
    public async Task SendOrderAsync_Letter_ReturnsLabel()
    {
        var letter = new Parcel { Type = ParcelType.Letter, Length = 30, Width = 20, Height = 1, Weight = 0.4m };

        await SendAndCancelAsync(TestClient.CreateOrder(await FindDhlServiceAsync(), letter));
    }

    [Fact]
    public async Task SendOrderAsync_ParcelLockerToParcelLocker_ReturnsLabel()
    {
        var structure = await Client.GetServiceStructureAsync(Token);
        var service = structure.Services.First(candidate => candidate is { Supplier: "INPOST", DoorToPoint: true, PointToPoint: true });

        await SendAndCancelAsync(
            TestClient.CreateOrder(service.ServiceId, senderPoint: "KRA01A", receiverPoint: "KRA01M"));
    }

    [Fact]
    public async Task SendOrderAsync_DocumentReturn_IsCharged()
    {
        var serviceId = await FindDhlServiceAsync();
        var basePrice = await ValuateAsync(TestClient.CreateOrder(serviceId));

        var order = await SendAndCancelAsync(
            TestClient.CreateOrder(serviceId, options: new Dictionary<int, int> { [DocumentReturn] = 1 }));

        order.PriceGross.Should().BeGreaterThan(basePrice.PriceGross!.Value);
    }

    private async Task<int> FindDhlServiceAsync()
    {
        var structure = await Client.GetServiceStructureAsync(Token);
        var valuation = await Client.ValuateOrderAsync(TestClient.CreateOrder(serviceId: null), Token);
        return structure.Services.First(candidate =>
            candidate is { Supplier: "DHL", DoorToDoor: true, PickupCourier: not CourierPickup.Required } &&
            valuation.PriceTable.ContainsKey(candidate.ServiceId)).ServiceId;
    }

    private async Task<ServicePrice> ValuateAsync(Order order) =>
        (await Client.ValuateOrderAsync(order, Token)).PriceTable[order.ServiceId!.Value];

    private async Task<OrderDetails> SendAndCancelAsync(Order order)
    {
        var created = await Client.SendOrderAsync(order, Token);
        try
        {
            (await Client.GetWaybillAsync(created.Id, Token)).Content.Should().NotBeEmpty();
            return await Client.GetOrderAsync(created.Id, Token);
        }
        finally
        {
            await Client.CancelOrderAsync(created.Id, CancellationToken.None);
        }
    }
}
