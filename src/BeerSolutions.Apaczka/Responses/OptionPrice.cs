using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class OptionPrice
{
    public string? OptionId { get; init; }

    public string? Name { get; init; }

    /// <summary>Net price in grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? Price { get; init; }

    /// <summary>Grosze (1 PLN = 100).</summary>
    [JsonConverter(typeof(GroszeConverter))]
    public int? PriceGross { get; init; }
}
