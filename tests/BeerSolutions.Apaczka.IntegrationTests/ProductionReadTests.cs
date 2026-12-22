using System.Text.Json;
using BeerSolutions.Apaczka.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace BeerSolutions.Apaczka.IntegrationTests;

/// <summary>Only calls that change nothing on the account belong here.</summary>
public sealed class ProductionReadTests : IAsyncDisposable
{
    private readonly ServiceProvider _provider;

    public ProductionReadTests()
    {
        Assert.SkipUnless(
            Environment.GetEnvironmentVariable("APACZKA_PRODUCTION_READS") == "1",
            "APACZKA_PRODUCTION_READS is not set to 1.");
        _provider = TestClient.CreateProvider(
            ApaczkaOptions.ProductionAddress,
            Environment.GetEnvironmentVariable("APACZKA_APP_ID"),
            Environment.GetEnvironmentVariable("APACZKA_APP_SECRET"));
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private IApaczkaClient Client => _provider.GetRequiredService<IApaczkaClient>();

    public ValueTask DisposeAsync() => _provider?.DisposeAsync() ?? ValueTask.CompletedTask;

    [Fact]
    public async Task GetServiceStructureAsync_Account_ReturnsKnownFieldsOnly()
    {
        var structure = await Client.GetServiceStructureAsync(Token);

        structure.Services.Should().NotBeEmpty().And.OnlyContain(service =>
            service.ServiceId > 0 && service.Name != null && service.Supplier != null && service.AdditionalData == null);
        structure.Options.Should().NotBeEmpty();
        structure.PackageTypes.Keys.Should().BeEquivalentTo(
            Enum.GetValues<ParcelType>().Select(type => JsonSerializer.SerializeToElement(type).GetString()));
        structure.PointTypes.Should().NotBeEmpty();
        structure.PickupTypes.Should().NotBeEmpty();
        structure.UnitTypes.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("UPS")]
    [InlineData("PWR")]
    [InlineData("CBL")]
    public async Task GetPointsAsync_Network_ReturnsPoints(string type)
    {
        var points = await Client.GetPointsAsync(type, "PL", cancellationToken: Token);

        points.Should().NotBeEmpty();
        points.All(point => point is { ForeignAddressId.Length: > 0, Address.CountryCode: "PL" }).Should().BeTrue();
    }

    [Fact]
    public async Task GetPointsAsync_UnknownType_ThrowsApiException()
    {
        await Client.Invoking(client => client.GetPointsAsync("UNKNOWN", cancellationToken: Token))
            .Should().ThrowAsync<ApaczkaApiException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(21)]
    public async Task GetPickupHoursAsync_Warsaw_ReturnsWindows(int? serviceId)
    {
        var hours = await Client.GetPickupHoursAsync("00-624", serviceId, Token);

        hours.Days.Should().NotBeEmpty();
        hours.Days.SelectMany(day => day.Services).Should().NotBeEmpty()
            .And.OnlyContain(window => window.Service != null && window.From < window.To);
    }

    [Fact]
    public async Task ValuateOrderAsync_WithAndWithoutService_ReturnsSamePrice()
    {
        var all = await Client.ValuateOrderAsync(TestClient.CreateOrder(serviceId: null), Token);
        var (serviceId, price) = all.PriceTable.First();

        var single = await Client.ValuateOrderAsync(TestClient.CreateOrder(serviceId), Token);

        price.PriceGross.Should().BePositive();
        single.PriceTable.Should().ContainSingle().Which.Value.PriceGross.Should().Be(price.PriceGross);
    }

    [Fact]
    public async Task GetOrdersAsync_FirstPage_RespectsLimit()
    {
        var orders = await Client.GetOrdersAsync(limit: 5, cancellationToken: Token);

        orders.Count.Should().BeLessThanOrEqualTo(5);
    }

    [Fact]
    public async Task GetMeAsync_Account_ReturnsProfile()
    {
        var me = await Client.GetMeAsync(Token);

        me.Account!.CustomerId.Should().BePositive();
        me.User!.Id.Should().BePositive();
    }

    [Fact]
    public async Task GetOrderAsync_UnknownOrder_ThrowsApiException()
    {
        var assertion = await Client.Invoking(client => client.GetOrderAsync(1, Token))
            .Should().ThrowAsync<ApaczkaApiException>();

        assertion.Which.Status.Should().Be(400);
    }

    [Fact]
    public async Task GetTrackingAsync_UnknownWaybill_ThrowsApiException()
    {
        var assertion = await Client.Invoking(client => client.GetTrackingAsync("0000000000000", Token))
            .Should().ThrowAsync<ApaczkaApiException>();

        assertion.Which.Status.Should().Be(400);
    }

    [Fact]
    public async Task GetServiceStructureAsync_WrongSecret_ThrowsApiException()
    {
        await using var provider = TestClient.CreateProvider(
            ApaczkaOptions.ProductionAddress,
            Environment.GetEnvironmentVariable("APACZKA_APP_ID"),
            "wrong");

        await provider.GetRequiredService<IApaczkaClient>()
            .Invoking(client => client.GetServiceStructureAsync(Token))
            .Should().ThrowAsync<ApaczkaApiException>();
    }
}
