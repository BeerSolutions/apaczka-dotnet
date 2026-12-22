namespace BeerSolutions.Apaczka;

public sealed class ApaczkaOptions
{
    public static readonly Uri ProductionAddress = new("https://www.apaczka.pl/api/v2/");

    public static readonly Uri SandboxAddress = new("https://panel-sandbox.apaczka.pl/api/v2/");

    public string AppId { get; set; } = "";

    public string AppSecret { get; set; } = "";

    /// <summary>Production by default. Must use HTTPS and end with a slash.</summary>
    public Uri BaseAddress { get; set; } = ProductionAddress;

    /// <summary>Applies to a single attempt.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>How many times a read is repeated after a network error. Writes and timeouts are never retried.</summary>
    public int ReadRetryCount { get; set; } = 2;
}
