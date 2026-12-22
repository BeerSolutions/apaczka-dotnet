namespace BeerSolutions.Apaczka;

/// <summary>The API rejected the request.</summary>
public sealed class ApaczkaApiException : ApaczkaException
{
    internal ApaczkaApiException(string endpoint, int status, string? apiMessage)
        : base($"Apaczka {endpoint} returned status {status}. See {nameof(ApiMessage)} for the reason.")
    {
        Status = status;
        ApiMessage = apiMessage;
    }

    /// <summary>Status from the response body; the HTTP status is 200 even for errors.</summary>
    public int Status { get; }

    /// <summary>Kept out of <see cref="Exception.Message"/>, because it can quote personal data from the request.</summary>
    public string? ApiMessage { get; }
}
