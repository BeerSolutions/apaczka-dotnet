using System.Globalization;
using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

internal sealed class LenientInt32Converter : ReadOnlyJsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = ScalarReader.ReadNumberText(ref reader);
        if (text is null)
        {
            return null;
        }

        return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new JsonException();
    }
}
