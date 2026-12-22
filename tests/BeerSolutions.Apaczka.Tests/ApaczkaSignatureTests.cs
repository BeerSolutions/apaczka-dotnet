namespace BeerSolutions.Apaczka.Tests;

// Expected values come from `openssl dgst -sha256 -hmac test_app_secret`.
public sealed class ApaczkaSignatureTests
{
    [Theory]
    [InlineData("service_structure/", "{}", 1700000000, "7cd8e2ad09cd663d911caf33b758e7c844b6148277521b87f15026b0274c2e5a")]
    [InlineData("tracking/WB123/", "{}", 1700000600, "16ab1308807a78aa6da052c2188fb0130f10ad89af4e4b437b7af35bcff7517c")]
    [InlineData("orders/", """{"page":2,"limit":10}""", 1700000600, "f4c9a6892548512d23ab355a2cb58650c93ea1531ecef292d8dfc1f8c3a80ef4")]
    public void ForRequest_KnownInput_MatchesOpenSsl(string route, string request, long expires, string expected)
    {
        ApaczkaSignature.ForRequest("test_app_id", "test_app_secret", route, request, expires).Should().Be(expected);
    }
}
