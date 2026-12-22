namespace BeerSolutions.Apaczka.Responses;

internal sealed class OrdersResponse
{
    public required IReadOnlyList<OrderSummary> Orders { get; init; }
}
