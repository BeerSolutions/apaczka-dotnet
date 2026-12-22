using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class TypeDescription
{
    public string? Type { get; init; }

    [JsonPropertyName("desc")]
    public string? Description { get; init; }
}
