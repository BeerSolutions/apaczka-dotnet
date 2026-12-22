namespace BeerSolutions.Apaczka.Requests;

public sealed class Notifications
{
    public NotificationChannels? New { get; init; }

    public NotificationChannels? Sent { get; init; }

    public NotificationChannels? Exception { get; init; }

    public NotificationChannels? Delivered { get; init; }
}
