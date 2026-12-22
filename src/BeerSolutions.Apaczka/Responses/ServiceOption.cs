using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class ServiceOption
{
    public string? Type { get; init; }

    public string? Name { get; init; }

    [JsonPropertyName("desc")]
    public string? Description { get; init; }
}
