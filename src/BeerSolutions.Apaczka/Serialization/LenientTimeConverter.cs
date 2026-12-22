using System.Globalization;
using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

internal sealed class LenientTimeConverter : ReadOnlyJsonConverter<TimeOnly?>
{
    private static readonly string[] Formats = ["H:mm", "H:mm:ss"];

    public override TimeOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = ScalarReader.ReadNumberText(ref reader);
        if (text is null)
        {
            return null;
        }

        return TimeOnly.TryParseExact(text, Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
            ? value
            : throw new JsonException();
    }
}
