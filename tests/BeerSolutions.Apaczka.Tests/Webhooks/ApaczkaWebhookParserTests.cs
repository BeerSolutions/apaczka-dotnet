using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using BeerSolutions.Apaczka.Webhooks;

namespace BeerSolutions.Apaczka.Tests.Webhooks;

// Signatures come from `openssl dgst -sha256 -hmac test_app_secret`.
public sealed class ApaczkaWebhookParserTests
{
    private const string Signature = "9511d9848e42dc3fbf77698d59a0ad4971b3732756717e369a09b7ae1fc4ee3a";
    private const string UnicodeSignature = "6c0cf927d59c383eb5b94178ddee8fc33c55f73e14d485dde5b6643d2163413c";
    private const string EmptyStatusesSignature = "7087b7d227b6f164f7f008357305cc8247ae5cd0572cf26607ae544e9327eb3c";

    private const string UnexpectedShapeSignature = "dbd3decfa60cd9574d28f9d4f02ac38f494e4134d3c1439a6afebbdf51f3d629";

    private const string Response =
        """{"orderNumber":"435397465","trackingNumber":"0000879334592Q","operator":"DPD","statuses":[{"status":"ON_THE_WAY","updatedAt":"2026-08-18T08:00:00","trackingOperatorStatuses":[{"status":"IN_TRANSIT","statusDetailed":"Przesyłka w drodze","place":"Kraków","description":"W trasie / na dworze pada","updatedAt":"2026-08-18T08:00:00"}]}]}""";

    private readonly ApaczkaWebhookParser _parser = new("test_app_id", "test_app_secret");

    [Fact]
    public void Parse_ValidSignature_ReadsNotification()
    {
        var notification = _parser.Parse(Body(Signature, Response));

        notification.OrderNumber.Should().Be("435397465");
        notification.TrackingNumber.Should().Be("0000879334592Q");
        notification.Operator.Should().Be("DPD");
        var status = notification.Statuses.Should().ContainSingle().Subject;
        status.Status.Should().Be(WebhookStatus.OnTheWay);
        status.UpdatedAt.Should().Be(new DateTime(2026, 8, 18, 8, 0, 0, DateTimeKind.Unspecified));
        var carrierStatus = status.CarrierStatuses.Should().ContainSingle().Subject;
        carrierStatus.DetailedStatus.Should().Be("Przesyłka w drodze");
        carrierStatus.Place.Should().Be("Kraków");
    }

    [Fact]
    public void Parse_EscapedUnicodeAndSlashes_VerifiesUnescapedForm()
    {
        var response = Escape(Response.Replace("W trasie / na dworze pada", "Łódź/Gdańsk — čučoriedka"));
        response.Should().NotContain("Łódź").And.Contain("\\/");

        var notification = _parser.Parse(Body(UnicodeSignature, response));

        notification.Statuses[0].CarrierStatuses[0].Description.Should().Be("Łódź/Gdańsk — čučoriedka");
    }

    [Fact]
    public void Parse_NoStatuses_ReadsNotification()
    {
        var body = Body(
            EmptyStatusesSignature,
            """{"orderNumber":"435397465","trackingNumber":"0000879334592Q","operator":"DPD","statuses":[]}""");

        _parser.Parse(body).Statuses.Should().BeEmpty();
    }

    [Fact]
    public void Parse_TamperedResponse_Throws()
    {
        var body = Body(Signature, Response.Replace("435397465", "999999999"));

        _parser.Invoking(p => p.Parse(body)).Should().Throw<ApaczkaWebhookException>()
            .Which.Message.Should().NotContain("999999999");
    }

    [Fact]
    public void Parse_AuthenticUnexpectedShape_SaysSignatureMatches()
    {
        var body = Body(
            UnexpectedShapeSignature,
            """{"orderNumber":"435397465","statuses":[{"status":"ON_THE_WAY","updatedAt":"yesterday"}]}""");

        _parser.Invoking(p => p.Parse(body)).Should().Throw<ApaczkaWebhookException>()
            .WithMessage("*signature matches*unexpected shape*");
    }

    [Fact]
    public void TryParse_UnpairedSurrogateInBody_ReturnsFalse()
    {
        _parser.TryParse("{\"signature\":\"\ud800\"}", out _).Should().BeFalse();
    }

    [Fact]
    public void TryParse_WrongSecret_ReturnsFalse()
    {
        var parser = new ApaczkaWebhookParser("test_app_id", "wrong_secret");

        parser.TryParse(Body(Signature, Response), out var notification).Should().BeFalse();
        notification.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html>not json</html>")]
    [InlineData("[]")]
    [InlineData("""{"response":{"orderNumber":"1"}}""")]
    [InlineData("""{"signature":"abc"}""")]
    [InlineData("""{"signature":null,"response":{}}""")]
    [InlineData("""{"signature":"abc","response":"text"}""")]
    [InlineData("""{"signature":"abc","response":{"a":1,"a":2}}""")]
    [InlineData("""{"signature":"abc","response":{"a":"\ud800"}}""")]
    [InlineData("""{"signature":"\ud800","response":{"a":1}}""")]
    [InlineData("""{"signature":"abc","response":{"\ud800":1}}""")]
    public void TryParse_MalformedBody_ReturnsFalse(string body)
    {
        _parser.TryParse(body, out _).Should().BeFalse();
        _parser.Invoking(p => p.Parse(body)).Should().Throw<ApaczkaWebhookException>();
    }

    private static string Body(string signature, string response) =>
        $$"""{"signature":"{{signature}}","response":{{response}}}""";

    private static string Escape(string json)
    {
        using var document = JsonDocument.Parse(json);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Encoder = JavaScriptEncoder.Default }))
        {
            document.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray()).Replace("/", "\\/");
    }
}
