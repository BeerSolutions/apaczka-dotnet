using System.IO.Compression;
using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace BeerSolutions.Apaczka.Tests;

public sealed class ApaczkaClientErrorTests
{
    private const string OrderJson = """{"order":{"id":1}}""";

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public static TheoryData<Func<IApaczkaClient, Task>> Writes => new()
    {
        client => client.SendOrderAsync(Orders.Minimal(), Token),
        client => client.CancelOrderAsync(1, Token),
        client => client.GetTurnInAsync([1], Token),
        client => client.ValidateVatIdAsync("1", Token),
        client => client.RegisterCustomerAsync(new() { Login = "l", Email = "e", Password = "p", Phone = "1" }, Token),
    };

    [Theory]
    [InlineData("null", HttpStatusCode.OK)]
    [InlineData("[]", HttpStatusCode.OK)]
    [InlineData("null", HttpStatusCode.BadRequest)]
    public async Task Call_ErrorEnvelope_ThrowsApiException(string response, HttpStatusCode httpStatus)
    {
        var handler = StubHttpHandler.Returning(
            $$"""{"status":400,"message":"Order jan@example.com not found","response":{{response}}}""",
            httpStatus);
        var client = ClientFactory.Create(handler, readRetryCount: 2);

        var assertion = await client.Invoking(c => c.GetTrackingAsync("SECRET-WAYBILL", Token))
            .Should().ThrowAsync<ApaczkaApiException>();

        assertion.Which.Status.Should().Be(400);
        assertion.Which.ApiMessage.Should().Be("Order jan@example.com not found");
        assertion.Which.ToString().Should().NotContainAny("jan@example.com", "SECRET-WAYBILL");
        handler.Requests.Should().ContainSingle();
    }

    [Theory]
    [InlineData("<html>jan@example.com</html>", HttpStatusCode.BadGateway)]
    [InlineData("", HttpStatusCode.OK)]
    [InlineData("null", HttpStatusCode.OK)]
    [InlineData("""{"error":"jan@example.com"}""", HttpStatusCode.Forbidden)]
    [InlineData("""{"status":200,"message":"","response":null}""", HttpStatusCode.OK)]
    [InlineData("""{"status":200,"message":""}""", HttpStatusCode.OK)]
    [InlineData("""{"status":200,"message":"","response":[]}""", HttpStatusCode.OK)]
    [InlineData("""{"status":200,"message":"","response":{"order":{"id":"jan@example.com"}}}""", HttpStatusCode.OK)]
    public async Task Call_UnexpectedBody_ThrowsResponseExceptionWithoutQuotingIt(string body, HttpStatusCode httpStatus)
    {
        var client = ClientFactory.Create(StubHttpHandler.Returning(body, httpStatus));

        var assertion = await client.Invoking(c => c.GetOrderAsync(1, Token))
            .Should().ThrowAsync<ApaczkaResponseException>();

        assertion.Which.HttpStatusCode.Should().Be(httpStatus);
        assertion.Which.ToString().Should().NotContain("jan@example.com");
    }

    [Fact]
    public async Task Call_CorruptedCompressedBody_ThrowsTransportException()
    {
        var handler = new StubHttpHandler(_ => new HttpResponseMessage
        {
            Content = new StreamContent(new GZipStream(new MemoryStream("not gzip"u8.ToArray()), CompressionMode.Decompress)),
        });

        await ClientFactory.Create(handler).Invoking(c => c.SendOrderAsync(Orders.Minimal(), Token))
            .Should().ThrowAsync<ApaczkaTransportException>();
    }

    [Fact]
    public async Task Read_NetworkErrors_RetriesWithFreshSignature()
    {
        var time = new FakeTimeProvider(DateTimeOffset.FromUnixTimeSeconds(1700000000)) { AutoAdvanceAmount = TimeSpan.FromSeconds(1) };
        var handler = new StubHttpHandler(attempt => attempt < 3
            ? throw new HttpRequestException("reset")
            : StubHttpHandler.Response(ClientFactory.Success(OrderJson)));

        var call = ClientFactory.Create(handler, time, readRetryCount: 2).GetOrderAsync(1, Token);
        while (!call.IsCompleted)
        {
            time.Advance(TimeSpan.FromSeconds(1));
            await Task.Yield();
        }

        (await call).Id.Should().Be(1);
        handler.Requests.Should().HaveCount(3);
        handler.Requests.Select(request => request.Form["expires"]).Should().OnlyHaveUniqueItems();
        handler.Requests.Select(request => request.Form["signature"]).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task Read_NetworkErrorsBeyondLimit_ThrowsTransportException()
    {
        var handler = new StubHttpHandler(_ => throw new HttpRequestException("reset"));

        var assertion = await ClientFactory.Create(handler, readRetryCount: 1)
            .Invoking(c => c.GetOrderAsync(1, Token))
            .Should().ThrowAsync<ApaczkaTransportException>();

        assertion.Which.IsTimeout.Should().BeFalse();
        handler.Requests.Should().HaveCount(2);
    }

    [Theory]
    [MemberData(nameof(Writes), DisableDiscoveryEnumeration = true)]
    public async Task Write_NetworkError_IsNeverRetried(Func<IApaczkaClient, Task> write)
    {
        var handler = new StubHttpHandler(_ => throw new HttpRequestException("reset"));
        var client = ClientFactory.Create(handler, readRetryCount: 5);

        await client.Invoking(write).Should().ThrowAsync<ApaczkaTransportException>();

        handler.Requests.Should().ContainSingle();
    }

    [Fact]
    public async Task Read_Timeout_ThrowsTransportExceptionWithoutRetry()
    {
        var handler = new StubHttpHandler(_ => throw new TaskCanceledException());
        var client = ClientFactory.Create(handler, readRetryCount: 2);

        var assertion = await client.Invoking(c => c.GetOrderAsync(1, Token))
            .Should().ThrowAsync<ApaczkaTransportException>();

        assertion.Which.IsTimeout.Should().BeTrue();
        handler.Requests.Should().ContainSingle();
    }

    [Fact]
    public async Task Call_CancelledByCaller_ThrowsOperationCanceledException()
    {
        using var source = new CancellationTokenSource();
        await source.CancelAsync();
        var client = ClientFactory.Create(StubHttpHandler.Returning(""));

        await client.Invoking(c => c.GetOrderAsync(1, source.Token)).Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task Call_WithLogging_LogsNeitherSecretsNorIdentifiers()
    {
        var logger = Substitute.For<ILogger>();
        logger.IsEnabled(Arg.Any<LogLevel>()).Returns(true);
        var handler = new StubHttpHandler(attempt => attempt == 1
            ? throw new HttpRequestException("reset")
            : StubHttpHandler.Response("""{"status":400,"message":"jan@example.com","response":null}"""));

        await ClientFactory.Create(handler, logger: logger, readRetryCount: 1)
            .Invoking(c => c.GetTrackingAsync("SECRET-WAYBILL", Token))
            .Should().ThrowAsync<ApaczkaApiException>();

        var messages = logger.ReceivedCalls()
            .Where(call => call.GetMethodInfo().Name == nameof(ILogger.Log))
            .Select(call => call.GetArguments()[2]!.ToString())
            .ToList();
        messages.Should().HaveCount(2).And.OnlyContain(message => message!.Contains("tracking/{waybill}/"));
        string.Concat(messages).Should().NotContainAny("SECRET-WAYBILL", "test_app_id", "test_app_secret", "jan@example.com");
    }
}
