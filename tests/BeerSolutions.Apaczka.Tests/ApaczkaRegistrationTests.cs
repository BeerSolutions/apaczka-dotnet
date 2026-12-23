using System.Net;
using BeerSolutions.Apaczka.Webhooks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace BeerSolutions.Apaczka.Tests;

public sealed class ApaczkaRegistrationTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AddApaczka_ValidOptions_ResolvesWorkingClient()
    {
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));
        var loggerProvider = Substitute.For<ILoggerProvider>();
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace).AddProvider(loggerProvider));
        services.AddApaczka(Configure).ConfigurePrimaryHttpMessageHandler(() => handler);
        await using var provider = services.BuildServiceProvider();

        var order = await provider.GetRequiredService<IApaczkaClient>().GetOrderAsync(1, Token);

        order.Id.Should().Be(1);
        handler.Requests.Single().Url.Should().Be("https://www.apaczka.pl/api/v2/order/1/");
        provider.GetRequiredService<ApaczkaWebhookParser>().Should().NotBeNull();
        loggerProvider.DidNotReceive().CreateLogger(Arg.Is<string>(name => name.StartsWith("System.Net.Http")));
    }

    [Fact]
    public async Task AddApaczka_ConfiguredHttpClient_SendsUserAgentAndTimesOut()
    {
        var handler = new HangingHandler();
        var services = new ServiceCollection();
        services.AddApaczka(options =>
        {
            Configure(options);
            options.Timeout = TimeSpan.FromMilliseconds(50);
        }).ConfigurePrimaryHttpMessageHandler(() => handler);
        await using var provider = services.BuildServiceProvider();

        var assertion = await provider.GetRequiredService<IApaczkaClient>()
            .Invoking(client => client.GetOrderAsync(1, Token))
            .Should().ThrowAsync<ApaczkaTransportException>();

        assertion.Which.IsTimeout.Should().BeTrue();
        handler.UserAgent.Should().StartWith("BeerSolutions.Apaczka/");
    }

    [Fact]
    public void AddApaczka_PrimaryHandler_DecompressesAndDoesNotRedirect()
    {
        var services = new ServiceCollection();
        var name = services.AddApaczka(Configure).Name;
        using var provider = services.BuildServiceProvider();

        var handler = provider.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(name);
        while (handler is DelegatingHandler { InnerHandler: { } inner })
        {
            handler = inner;
        }

        var primary = handler.Should().BeOfType<SocketsHttpHandler>().Subject;
        primary.AutomaticDecompression.Should().Be(DecompressionMethods.GZip | DecompressionMethods.Deflate);
        primary.AllowAutoRedirect.Should().BeFalse();
    }

    [Fact]
    public async Task AddApaczka_OptionsBoundFromConfiguration_UsesThem()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Apaczka:AppId"] = "configured_app_id",
                ["Apaczka:AppSecret"] = "configured_app_secret",
                ["Apaczka:BaseAddress"] = "https://panel-sandbox.apaczka.pl/api/v2/",
            })
            .Build();
        var handler = StubHttpHandler.Returning(ClientFactory.Success("""{"order":{"id":1}}"""));
        var services = new ServiceCollection();
        services.AddLogging();
        services.Configure<ApaczkaOptions>(configuration.GetSection("Apaczka"));
        services.AddApaczka().ConfigurePrimaryHttpMessageHandler(() => handler);
        await using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IStartupValidator>().Validate();
        await provider.GetRequiredService<IApaczkaClient>().GetOrderAsync(1, Token);

        var options = provider.GetRequiredService<IOptions<ApaczkaOptions>>().Value;
        options.AppId.Should().Be("configured_app_id");
        options.AppSecret.Should().Be("configured_app_secret");
        handler.Requests.Single().Url.Should().Be("https://panel-sandbox.apaczka.pl/api/v2/order/1/");
    }

    [Fact]
    public void AddApaczka_OptionsNotConfigured_FailsValidation()
    {
        var services = new ServiceCollection();
        services.AddApaczka();
        using var provider = services.BuildServiceProvider();

        provider.Invoking(p => p.GetRequiredService<IStartupValidator>().Validate())
            .Should().Throw<OptionsValidationException>();
    }

    public static TheoryData<Action<ApaczkaOptions>> InvalidOptions => new()
    {
        options => options.AppId = " ",
        options => options.AppSecret = "",
        options => options.BaseAddress = new Uri("http://www.apaczka.pl/api/v2/"),
        options => options.BaseAddress = new Uri("https://www.apaczka.pl/api/v2"),
        options => options.BaseAddress = new Uri("/api/v2/", UriKind.Relative),
        options => options.Timeout = TimeSpan.Zero,
        options => options.ReadRetryCount = -1,
    };

    [Theory]
    [MemberData(nameof(InvalidOptions), DisableDiscoveryEnumeration = true)]
    public void AddApaczka_InvalidOptions_FailsValidation(Action<ApaczkaOptions> invalidate)
    {
        var services = new ServiceCollection();
        services.AddApaczka(options =>
        {
            Configure(options);
            invalidate(options);
        });
        using var provider = services.BuildServiceProvider();

        provider.Invoking(p => p.GetRequiredService<IStartupValidator>().Validate())
            .Should().Throw<OptionsValidationException>();
    }

    private static void Configure(ApaczkaOptions options)
    {
        options.AppId = "test_app_id";
        options.AppSecret = "test_app_secret";
    }

    private sealed class HangingHandler : HttpMessageHandler
    {
        public string? UserAgent { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            UserAgent = request.Headers.UserAgent.ToString();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return new HttpResponseMessage();
        }
    }
}
