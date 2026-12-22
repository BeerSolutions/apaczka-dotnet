using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class ShipmentTracking
{
    public string? Service { get; init; }

    /// <summary>Newest first.</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<TrackingEvent> Events { get; init; }
}
