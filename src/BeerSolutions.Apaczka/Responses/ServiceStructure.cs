using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class ServiceStructure
{
    public required IReadOnlyList<CarrierService> Services { get; init; }

    /// <summary>Keyed by option ID.</summary>
    public IReadOnlyDictionary<string, ServiceOption> Options { get; init; } = new Dictionary<string, ServiceOption>();

    [JsonPropertyName("package_type")]
    public IReadOnlyDictionary<string, TypeDescription> PackageTypes { get; init; } = new Dictionary<string, TypeDescription>();

    [JsonPropertyName("points_type")]
    public IReadOnlyList<string> PointTypes { get; init; } = [];

    [JsonPropertyName("pickup_type")]
    public IReadOnlyDictionary<string, TypeDescription> PickupTypes { get; init; } = new Dictionary<string, TypeDescription>();

    [JsonPropertyName("unit_type")]
    public IReadOnlyDictionary<string, TypeDescription> UnitTypes { get; init; } = new Dictionary<string, TypeDescription>();
}
