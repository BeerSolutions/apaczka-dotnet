using System.Text.Json;

namespace BeerSolutions.Apaczka.Serialization;

/// <summary>PHP serializes an empty associative array as <c>[]</c>.</summary>
internal sealed class EmptyArrayAsNullConverter<T> : ReadOnlyJsonConverter<T>
    where T : class
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            return JsonSerializer.Deserialize<T>(ref reader, options);
        }

        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException();
        }

        return null;
    }
}
