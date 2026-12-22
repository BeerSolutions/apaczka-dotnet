using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public class OrderSummary
{
    public required int Id { get; init; }

    public int? ServiceId { get; init; }

    public string? ServiceName { get; init; }

    public string? Supplier { get; init; }

    public string? WaybillNumber { get; init; }

    public string? PickupNumber { get; init; }

    public string? TrackingUrl { get; init; }

    public string? Status { get; init; }

    public int? ShipmentsCount { get; init; }

    public string? Content { get; init; }

    public string? Comment { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<OrderAddress>))]
    public OrderAddress? Receiver { get; init; }

    /// <summary>Europe/Warsaw local time.</summary>
    public DateTime? Created { get; init; }

    /// <summary>Europe/Warsaw local time.</summary>
    public DateTime? Delivered { get; init; }

    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }
}
