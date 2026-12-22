using System.Text.Json;
using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Serialization;

internal static class ApaczkaJson
{
    public static readonly JsonSerializerOptions Request = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static readonly JsonSerializerOptions Response = CreateReadOptions(JsonNamingPolicy.SnakeCaseLower);

    public static readonly JsonSerializerOptions Webhook = CreateReadOptions(JsonNamingPolicy.CamelCase);

    private static JsonSerializerOptions CreateReadOptions(JsonNamingPolicy namingPolicy) => new()
    {
        PropertyNamingPolicy = namingPolicy,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        RespectNullableAnnotations = true,
        Converters =
        {
            new LenientStringConverter(),
            new LenientBooleanConverter(),
            new LenientInt32Converter(),
            new LenientDecimalConverter(),
            new LenientDateTimeConverter(),
            new LenientTimeConverter(),
            new LenientListConverterFactory(),
            new LenientDictionaryConverterFactory(),
        },
    };
}
