using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class TrackingEvent
{
    /// <summary>One of <see cref="TrackingStatus"/>.</summary>
    public string? Status { get; init; }

    [JsonPropertyName("status_original")]
    public string? CarrierStatus { get; init; }

    public string? Description { get; init; }

    public string? Place { get; init; }

    [JsonConverter(typeof(UtcTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; init; }
}
