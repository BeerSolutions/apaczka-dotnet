using System.Net;

namespace BeerSolutions.Apaczka;

/// <summary>The response is not valid JSON or has an unexpected shape. A write may still have taken effect.</summary>
public sealed class ApaczkaResponseException : ApaczkaException
{
    internal ApaczkaResponseException(string endpoint, HttpStatusCode httpStatusCode, string? path)
        : base($"Apaczka {endpoint} returned an unexpected response (HTTP {(int)httpStatusCode}, at {path ?? "$"}).")
    {
        HttpStatusCode = httpStatusCode;
    }

    public HttpStatusCode HttpStatusCode { get; }
}
