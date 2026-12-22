namespace BeerSolutions.Apaczka.Webhooks;

/// <summary>The tracking endpoint uses a different set, see <see cref="Responses.TrackingStatus"/>.</summary>
public static class WebhookStatus
{
    public const string New = "NEW";
    public const string ReadyToSend = "READY_TO_SEND";
    public const string Advising = "ADVISING";
    public const string Posted = "POSTED";
    public const string OnTheWay = "ON_THE_WAY";
    public const string OutForDelivery = "OUT_FOR_DELIVERY";
    public const string ReadyToPickup = "READY_TO_PICKUP";
    public const string Delivered = "DELIVERED";
    public const string WaitingForPayout = "WAITING_FOR_PAYOUT";

    /// <summary>The cash on delivery payout has been sent, not the parcel.</summary>
    public const string Sent = "SENT";

    public const string Avizo = "AVIZO";
    public const string ReminderSent = "REMINDER_SENT";
    public const string Other = "OTHER";
    public const string Unknown = "UNKNOWN";
    public const string PickupExpired = "PICKUP_EXPIRED";
    public const string Returned = "RETURNED";
    public const string Canceled = "CANCELED";
    public const string Claimed = "CLAIMED";
}
