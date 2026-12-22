using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Serialization;

/// <summary>PHP serializes an associative array as a list when it is empty or its keys are 0, 1, 2...</summary>
internal sealed class LenientDictionaryConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(
            typeof(DictionaryConverter<,>).MakeGenericType(typeToConvert.GetGenericArguments()))!;

    private sealed class DictionaryConverter<TKey, TValue> : ReadOnlyJsonConverter<IReadOnlyDictionary<TKey, TValue>>
        where TKey : notnull, IParsable<TKey>
    {
        public override bool HandleNull => true;

        public override IReadOnlyDictionary<TKey, TValue> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            var entries = new Dictionary<TKey, TValue>();
            if (reader.TokenType == JsonTokenType.Null)
            {
                return entries;
            }

            var isArray = reader.TokenType == JsonTokenType.StartArray;
            if (!isArray && reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException();
            }

            while (reader.Read() && reader.TokenType is not (JsonTokenType.EndArray or JsonTokenType.EndObject))
            {
                var name = entries.Count.ToString(CultureInfo.InvariantCulture);
                if (!isArray)
                {
                    name = reader.GetString();
                    reader.Read();
                }

                if (!TKey.TryParse(name, CultureInfo.InvariantCulture, out var key))
                {
                    throw new JsonException();
                }

                entries[key] = JsonSerializer.Deserialize<TValue>(ref reader, options) ?? throw new JsonException();
            }

            return entries;
        }
    }
}
