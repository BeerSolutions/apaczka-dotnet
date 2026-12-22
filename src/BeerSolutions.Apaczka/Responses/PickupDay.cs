namespace BeerSolutions.Apaczka.Responses;

public sealed class PickupDay
{
    public required DateOnly Date { get; init; }

    public IReadOnlyList<PickupWindow> Services { get; init; } = [];
}
