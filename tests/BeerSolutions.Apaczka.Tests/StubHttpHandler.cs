using System.Net;

namespace BeerSolutions.Apaczka.Tests;

internal sealed class StubHttpHandler : HttpMessageHandler
{
    private readonly Func<int, HttpResponseMessage> _respond;
    private readonly List<SentRequest> _requests = [];

    /// <param name="respond">Receives the number of the attempt, starting at 1.</param>
    public StubHttpHandler(Func<int, HttpResponseMessage> respond) => _respond = respond;

    public IReadOnlyList<SentRequest> Requests => _requests;

    public static StubHttpHandler Returning(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => Response(body, status));

    public static HttpResponseMessage Response(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body) };

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = await request.Content!.ReadAsStringAsync(cancellationToken);
        var form = body.Split('&')
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(pair => pair[0], pair => WebUtility.UrlDecode(pair[1]));
        _requests.Add(new SentRequest(request.Method, request.RequestUri!.AbsoluteUri, form));
        return _respond(_requests.Count);
    }
}
