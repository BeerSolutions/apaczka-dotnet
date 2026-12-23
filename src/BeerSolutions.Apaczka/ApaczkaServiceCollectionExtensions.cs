using System.Net;
using BeerSolutions.Apaczka.Webhooks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BeerSolutions.Apaczka;

public static class ApaczkaServiceCollectionExtensions
{
    private static readonly string UserAgent = $"BeerSolutions.Apaczka/{typeof(ApaczkaClient).Assembly.GetName().Version!.ToString(3)}";

    /// <summary>
    /// Registers <see cref="IApaczkaClient"/> and <see cref="ApaczkaWebhookParser"/>, which read
    /// <see cref="IOptions{TOptions}"/> of <see cref="ApaczkaOptions"/>. A resilience handler added to the returned
    /// builder also repeats writes, which can create duplicate paid orders.
    /// </summary>
    public static IHttpClientBuilder AddApaczka(this IServiceCollection services)
    {
        services.AddOptions<ApaczkaOptions>()
            .Validate(options => !string.IsNullOrWhiteSpace(options.AppId), "Apaczka AppId is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.AppSecret), "Apaczka AppSecret is required.")
            .Validate(options => IsValidBaseAddress(options.BaseAddress), "Apaczka BaseAddress must be an absolute HTTPS URL ending with a slash.")
            .Validate(options => options.Timeout > TimeSpan.Zero, "Apaczka Timeout must be positive.")
            .Validate(options => options.ReadRetryCount >= 0, "Apaczka ReadRetryCount cannot be negative.")
            .ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton(provider =>
        {
            var options = provider.GetRequiredService<IOptions<ApaczkaOptions>>().Value;
            return new ApaczkaWebhookParser(options.AppId, options.AppSecret);
        });

        // The default HTTP loggers write request URLs, which contain order and waybill numbers.
        return services.AddHttpClient<IApaczkaClient, ApaczkaClient>((httpClient, provider) =>
            {
                var options = provider.GetRequiredService<IOptions<ApaczkaOptions>>();
                httpClient.Timeout = options.Value.Timeout;
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
                return new ApaczkaClient(
                    httpClient,
                    options,
                    provider.GetRequiredService<TimeProvider>(),
                    provider.GetRequiredService<ILogger<ApaczkaClient>>());
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            })
            .RemoveAllLoggers();
    }

    /// <inheritdoc cref="AddApaczka(IServiceCollection)"/>
    public static IHttpClientBuilder AddApaczka(this IServiceCollection services, Action<ApaczkaOptions> configure) =>
        services.Configure(configure).AddApaczka();

    private static bool IsValidBaseAddress(Uri? address) =>
        address is { IsAbsoluteUri: true } &&
        address.Scheme == Uri.UriSchemeHttps &&
        address.AbsoluteUri.EndsWith('/');
}
