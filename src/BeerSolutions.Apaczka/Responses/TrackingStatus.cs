namespace BeerSolutions.Apaczka.Responses;

/// <summary>Webhooks use a different set, see <see cref="Webhooks.WebhookStatus"/>.</summary>
public static class TrackingStatus
{
    public const string New = "NEW";
    public const string Pickup = "PICKUP";
    public const string InTransit = "IN_TRANSIT";
    public const string Delivered = "DELIVERED";
    public const string DeliveredNoSystem = "DELIVERED_NO_SYSTEM";
    public const string Exception = "EXCEPTION";
    public const string ReturnedToShipper = "RETURNED_TO_SHIPPER";
    public const string Cancelled = "CANCELLED";
    public const string Correction = "CORRECTION";
    public const string Unknown = "UNKNOWN";
}
