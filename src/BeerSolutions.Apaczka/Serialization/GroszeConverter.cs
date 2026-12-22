using System.Globalization;
using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

/// <summary>The API returns amounts either as integer grosze (<c>992</c>) or as decimal PLN (<c>"9.92"</c>).</summary>
internal sealed class GroszeConverter : ReadOnlyJsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = ScalarReader.ReadNumberText(ref reader);
        if (text is null)
        {
            return null;
        }

        const NumberStyles Style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!decimal.TryParse(text, Style, CultureInfo.InvariantCulture, out var amount))
        {
            throw new JsonException();
        }

        var grosze = text.Contains('.') ? decimal.Round(amount * 100, MidpointRounding.AwayFromZero) : amount;
        return grosze is >= int.MinValue and <= int.MaxValue ? (int)grosze : throw new JsonException();
    }
}
