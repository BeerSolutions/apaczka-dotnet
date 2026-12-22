using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class DefaultPackage
{
    public string? ShipmentTypeCode { get; init; }

    /// <summary>Centimetres.</summary>
    public decimal? Length { get; init; }

    /// <summary>Centimetres.</summary>
    public decimal? Width { get; init; }

    /// <summary>Centimetres.</summary>
    public decimal? Height { get; init; }

    /// <summary>Kilograms.</summary>
    public decimal? Weight { get; init; }

    [JsonPropertyName("is_nstd")]
    public bool IsNonStandard { get; init; }

    public string? Content { get; init; }

    public string? Description { get; init; }

    /// <summary>Exactly as sent by the API, which does not say whether it is in PLN or grosze.</summary>
    public decimal? ShipmentValue { get; init; }

    public string? PickupType { get; init; }
}
