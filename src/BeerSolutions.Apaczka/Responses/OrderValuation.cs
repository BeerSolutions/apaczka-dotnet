namespace BeerSolutions.Apaczka.Responses;

public sealed class OrderValuation
{
    /// <summary>Keyed by service ID.</summary>
    public required IReadOnlyDictionary<int, ServicePrice> PriceTable { get; init; }
}
