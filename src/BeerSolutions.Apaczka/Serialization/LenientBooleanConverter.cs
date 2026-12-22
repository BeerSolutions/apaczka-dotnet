using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

internal sealed class LenientBooleanConverter : ReadOnlyJsonConverter<bool>
{
    public override bool HandleNull => true;

    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.True)
        {
            return true;
        }

        return ScalarReader.ReadNumberText(ref reader) switch
        {
            null or "0" or "false" => false,
            "1" or "true" => true,
            _ => throw new JsonException(),
        };
    }
}
