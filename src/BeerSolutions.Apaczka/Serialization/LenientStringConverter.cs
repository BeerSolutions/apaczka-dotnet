using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

internal sealed class LenientStringConverter : ReadOnlyJsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => ScalarReader.ReadRawText(ref reader),
            JsonTokenType.False => null,
            _ => throw new JsonException(),
        };
}
