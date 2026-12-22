using System.Text;
using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

internal static class ScalarReader
{
    /// <summary>Returns null for <c>null</c>, <c>false</c> and an empty string, which PHP uses for missing values.</summary>
    public static string? ReadNumberText(ref Utf8JsonReader reader)
    {
        var text = reader.TokenType switch
        {
            JsonTokenType.Null or JsonTokenType.False => null,
            JsonTokenType.Number => ReadRawText(ref reader),
            JsonTokenType.String => reader.GetString(),
            _ => throw new JsonException(),
        };
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    public static string ReadRawText(ref Utf8JsonReader reader) =>
        reader.HasValueSequence
            ? Encoding.UTF8.GetString(reader.ValueSequence)
            : Encoding.UTF8.GetString(reader.ValueSpan);
}
