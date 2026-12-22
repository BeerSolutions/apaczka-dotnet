using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<CustomsContentType>))]
public enum CustomsContentType
{
    [JsonStringEnumMemberName("SALE")]
    Sale,

    [JsonStringEnumMemberName("GIFT")]
    Gift,

    [JsonStringEnumMemberName("SAMPLE")]
    Sample,

    [JsonStringEnumMemberName("RETURN")]
    Return,

    [JsonStringEnumMemberName("RETURNING")]
    Returning,

    [JsonStringEnumMemberName("PASSIVE_PROCESSING")]
    PassiveProcessing,

    [JsonStringEnumMemberName("DOCUMENTS")]
    Documents,
}
