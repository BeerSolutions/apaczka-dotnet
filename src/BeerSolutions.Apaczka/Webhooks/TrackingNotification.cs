namespace BeerSolutions.Apaczka.Webhooks;

public sealed class TrackingNotification
{
    /// <summary>ID of the order in Apaczka.</summary>
    public required string OrderNumber { get; init; }

    public string? TrackingNumber { get; init; }

    public string? Operator { get; init; }

    public IReadOnlyList<NotificationStatus> Statuses { get; init; } = [];
}
