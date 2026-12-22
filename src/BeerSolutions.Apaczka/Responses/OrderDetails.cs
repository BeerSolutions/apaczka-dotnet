using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class OrderDetails : OrderSummary
{
    [JsonConverter(typeof(EmptyArrayAsNullConverter<OrderPickup>))]
    public OrderPickup? Pickup { get; init; }

    public IReadOnlyList<Shipment> Shipments { get; init; } = [];

    [JsonConverter(typeof(EmptyArrayAsNullConverter<OrderAddress>))]
    public OrderAddress? Sender { get; init; }

    /// <summary>Net price in grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? Price { get; init; }

    /// <summary>Grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? PriceGross { get; init; }

    /// <summary>
    /// VAT amount in grosze (1 PLN = 100), calculated from the prices because the API sends either an amount or a rate.
    /// </summary>
    [JsonIgnore]
    public int? PriceVat => PriceGross - Price;

    /// <summary>Cash on delivery amount in grosze (1 PLN = 100).</summary>
    [JsonPropertyName("cod")]
    [JsonConverter(typeof(GroszeConverter))]
    public int? CashOnDelivery { get; init; }

    [JsonPropertyName("cod_currency")]
    public string? CashOnDeliveryCurrency { get; init; }

    /// <summary>Grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? DeclarationValue { get; init; }
}
