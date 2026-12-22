using System.Text.Json;
using BeerSolutions.Apaczka.Webhooks;

namespace BeerSolutions.Apaczka.Tests.Webhooks;

public sealed class PhpJsonTests
{
    [Theory]
    [InlineData("""{ "a" : 15, "b" : [ true, null, -2 ] }""", """{"a":15,"b":[true,null,-2]}""")]
    [InlineData("""{"a":{},"b":[]}""", """{"a":[],"b":[]}""")]
    [InlineData("""["\u0141\u00f3d\u017a\/x","\ud83d\udce6","<&'+>"]""", """["Łódź/x","📦","<&'+>"]""")]
    [InlineData("""["\u0022\\\b\f\n\r\t\u001F"]""", """["\"\\\b\f\n\r\t\u001f"]""")]
    [InlineData("""["\u2028\u2029\u007f"]""", "[\"\u2028\u2029\u007f\"]")]
    public void Encode_JsonWithoutFractions_MatchesPhpJsonEncode(string json, string expected)
    {
        using var document = JsonDocument.Parse(json);

        PhpJson.Encode(document.RootElement).Should().Be(expected);
    }
}
