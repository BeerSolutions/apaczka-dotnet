using System.Text.Json;

namespace BeerSolutions.Apaczka.Responses;

public sealed class PickupDay
{
    public required DateOnly Date { get; init; }

    /// <summary>Keyed by service ID. The API does not document the shape of the values.</summary>
    public IReadOnlyDictionary<string, JsonElement> Services { get; init; } = new Dictionary<string, JsonElement>();
}
