using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Webhooks;

public sealed class NotificationStatus
{
    /// <summary>One of <see cref="WebhookStatus"/>.</summary>
    public string? Status { get; init; }

    /// <summary>Europe/Warsaw local time.</summary>
    public DateTime? UpdatedAt { get; init; }

    [JsonPropertyName("trackingOperatorStatuses")]
    public IReadOnlyList<CarrierStatus> CarrierStatuses { get; init; } = [];
}
