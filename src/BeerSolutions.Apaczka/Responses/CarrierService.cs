using System.Text.Json;
using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class CarrierService
{
    public int ServiceId { get; init; }

    [JsonInclude]
    [JsonPropertyName("id")]
    private int AlternativeId
    {
        init => ServiceId = value;
    }

    public string? Name { get; init; }

    public string? Supplier { get; init; }

    /// <summary>Display text such as "do 12:00".</summary>
    public string? DeliveryTime { get; init; }

    public bool Domestic { get; init; }

    public CourierPickup PickupCourier { get; init; }

    public bool DoorToDoor { get; init; }

    public bool DoorToPoint { get; init; }

    public bool PointToPoint { get; init; }

    public bool PointToDoor { get; init; }

    /// <summary>Fields returned by the API that have no property here.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalData { get; init; }
}
