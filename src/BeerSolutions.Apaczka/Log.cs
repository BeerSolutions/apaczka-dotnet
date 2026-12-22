using Microsoft.Extensions.Logging;

namespace BeerSolutions.Apaczka;

internal static partial class Log
{
    [LoggerMessage(LogLevel.Debug, "Apaczka {Endpoint} returned status {Status}")]
    public static partial void Completed(ILogger logger, string endpoint, int status);

    [LoggerMessage(LogLevel.Warning, "Apaczka {Endpoint} failed to respond, retrying after attempt {Attempt}")]
    public static partial void Retrying(ILogger logger, string endpoint, int attempt);
}
