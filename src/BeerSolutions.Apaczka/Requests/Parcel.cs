using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Requests;

public sealed class Parcel
{
    [JsonPropertyName("shipment_type_code")]
    public ParcelType? Type { get; init; }

    /// <summary>Centimetres.</summary>
    [JsonPropertyName("dimension1")]
    public required int Length { get; init; }

    /// <summary>Centimetres.</summary>
    [JsonPropertyName("dimension2")]
    public required int Width { get; init; }

    /// <summary>Centimetres.</summary>
    [JsonPropertyName("dimension3")]
    public required int Height { get; init; }

    /// <summary>Kilograms.</summary>
    public required decimal Weight { get; init; }

    [JsonPropertyName("is_nstd")]
    [JsonConverter(typeof(NumericBooleanConverter))]
    public bool IsNonStandard { get; init; }

    public string? Content { get; init; }

    public string? Comment { get; init; }

    /// <summary>The API reads items from the first parcel only, so declare all of them there.</summary>
    [JsonPropertyName("customs_data")]
    public IReadOnlyList<CustomsItem>? CustomsItems { get; init; }

    /// <summary>
    /// Poczta Polska Ukraina requires it on the first parcel when <see cref="Order.CustomsContentType"/> is
    /// <see cref="CustomsContentType.Sale"/>.
    /// </summary>
    public IReadOnlyList<CustomsAttachedDocument>? CustomsAttachedDocuments { get; init; }
}
