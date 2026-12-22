using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BeerSolutions.Apaczka.Tests;

internal static class ClientFactory
{
    public static ApaczkaClient Create(
        StubHttpHandler handler,
        TimeProvider? timeProvider = null,
        ILogger<ApaczkaClient>? logger = null,
        int readRetryCount = 0)
    {
        var options = new ApaczkaOptions
        {
            AppId = "test_app_id",
            AppSecret = "test_app_secret",
            BaseAddress = new Uri("https://api.example.com/api/v2/"),
            ReadRetryCount = readRetryCount,
        };
        return new ApaczkaClient(
            new HttpClient(handler),
            Options.Create(options),
            timeProvider ?? TimeProvider.System,
            logger ?? NullLogger<ApaczkaClient>.Instance);
    }

    public static ApaczkaClient Responding(string response) =>
        Create(StubHttpHandler.Returning(Success(response)));

    public static string Success(string response) => $$"""{"status":200,"message":"","response":{{response}}}""";
}
