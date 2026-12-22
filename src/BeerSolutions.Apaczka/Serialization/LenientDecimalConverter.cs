using System.Globalization;
using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

internal sealed class LenientDecimalConverter : ReadOnlyJsonConverter<decimal?>
{
    public override decimal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = ScalarReader.ReadNumberText(ref reader);
        if (text is null)
        {
            return null;
        }

        return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new JsonException();
    }
}
