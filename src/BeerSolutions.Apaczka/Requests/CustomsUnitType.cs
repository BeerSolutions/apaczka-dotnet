using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<CustomsUnitType>))]
public enum CustomsUnitType
{
    [JsonStringEnumMemberName("PCS")]
    Piece,

    [JsonStringEnumMemberName("PKG")]
    Package,
}
