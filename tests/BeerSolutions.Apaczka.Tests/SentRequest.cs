namespace BeerSolutions.Apaczka.Tests;

internal sealed record SentRequest(HttpMethod Method, string Url, IReadOnlyDictionary<string, string> Form)
{
    public string Payload => Form["request"];
}
