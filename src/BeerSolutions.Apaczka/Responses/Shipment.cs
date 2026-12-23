using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class Shipment
{
    public string? ShipmentTypeCode { get; init; }

    /// <summary>Kilograms.</summary>
    public decimal? Weight { get; init; }

    /// <summary>Kilograms.</summary>
    [JsonPropertyName("weight_billable")]
    public decimal? BillableWeight { get; init; }

    /// <summary>Centimetres.</summary>
    public decimal? Length { get; init; }

    /// <summary>Centimetres.</summary>
    public decimal? Width { get; init; }

    /// <summary>Centimetres.</summary>
    public decimal? Height { get; init; }

    public string? Content { get; init; }

    public string? Comment { get; init; }

    public string? WaybillNumber { get; init; }

    [JsonPropertyName("is_nstd")]
    public bool IsNonStandard { get; init; }

    /// <summary>Net price in grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? Price { get; init; }

    /// <summary>
    /// VAT amount in grosze (1 PLN = 100), calculated from the prices because the API sends either an amount or a rate.
    /// </summary>
    [JsonIgnore]
    public int? PriceVat => PriceGross - Price;

    /// <summary>Grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? PriceGross { get; init; }
}
