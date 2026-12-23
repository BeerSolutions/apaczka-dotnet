using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

public sealed class Order
{
    /// <summary>
    /// Required when sending an order. When omitted from a valuation, every service able to carry the shipment is priced.
    /// </summary>
    public int? ServiceId { get; init; }

    public required OrderAddresses Address { get; init; }

    [JsonPropertyName("shipment")]
    public required IReadOnlyList<Parcel> Parcels { get; init; }

    public Pickup? Pickup { get; init; }

    [JsonPropertyName("notification")]
    public Notifications? Notifications { get; init; }

    [JsonPropertyName("cod")]
    public CashOnDelivery? CashOnDelivery { get; init; }

    /// <summary>Additional services keyed by option ID from the service structure; 1 enables the option.</summary>
    [JsonPropertyName("option")]
    public IReadOnlyDictionary<int, int>? Options { get; init; }

    /// <summary>Declared value in grosze (1 PLN = 100).</summary>
    public int? ShipmentValue { get; init; }

    public string? Content { get; init; }

    public string? Comment { get; init; }

    /// <summary>Requests a label for Zebra printers.</summary>
    public bool? IsZebra { get; init; }

    /// <summary>Receives push-tracking webhooks for this order. Only some carriers support it.</summary>
    public Uri? PushTrackingUrl { get; init; }

    /// <summary>
    /// Required by Poczta Polska Ukraina, even when <see cref="Requests.Customs.ContentType"/> is set.
    /// </summary>
    public CustomsContentType? CustomsContentType { get; init; }

    public Customs? Customs { get; init; }
}
