using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<CustomsAttachedDocumentType>))]
public enum CustomsAttachedDocumentType
{
    [JsonStringEnumMemberName("INVOICE")]
    Invoice,
}
