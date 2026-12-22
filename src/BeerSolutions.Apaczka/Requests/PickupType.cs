using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<PickupType>))]
public enum PickupType
{
    /// <summary>The sender drops the parcel off, including at a parcel locker or another point.</summary>
    [JsonStringEnumMemberName("SELF")]
    Self,

    [JsonStringEnumMemberName("COURIER")]
    Courier,
}
