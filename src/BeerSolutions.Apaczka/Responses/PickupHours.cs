using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class PickupHours
{
    public string? PostalCode { get; init; }

    [JsonPropertyName("hours")]
    public required IReadOnlyList<PickupDay> Days { get; init; }
}
