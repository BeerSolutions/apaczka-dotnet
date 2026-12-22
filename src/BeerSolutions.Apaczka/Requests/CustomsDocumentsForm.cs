using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<CustomsDocumentsForm>))]
public enum CustomsDocumentsForm
{
    /// <summary>Not supported by FedEx services.</summary>
    [JsonStringEnumMemberName("ELECTRONIC")]
    Electronic,

    [JsonStringEnumMemberName("PAPER")]
    Paper,
}
