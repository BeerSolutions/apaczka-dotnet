using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

public sealed class NotificationChannels
{
    [JsonPropertyName("isReceiverEmail")]
    public bool ReceiverEmail { get; init; }

    [JsonPropertyName("isReceiverSms")]
    public bool ReceiverSms { get; init; }

    [JsonPropertyName("isSenderEmail")]
    public bool SenderEmail { get; init; }

    [JsonPropertyName("isSenderSms")]
    public bool SenderSms { get; init; }
}
