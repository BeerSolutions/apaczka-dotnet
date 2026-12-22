using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

[JsonConverter(typeof(JsonStringEnumConverter<CourierPickup>))]
public enum CourierPickup
{
    Unavailable = 0,
    Available = 1,
    Required = 2,
}
