using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Webhooks;

public sealed class CarrierStatus
{
    public string? Status { get; init; }

    [JsonPropertyName("statusDetailed")]
    public string? DetailedStatus { get; init; }

    public string? Place { get; init; }

    public string? Description { get; init; }

    /// <summary>Europe/Warsaw local time.</summary>
    public DateTime? UpdatedAt { get; init; }
}
