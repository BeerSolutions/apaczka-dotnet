namespace BeerSolutions.Apaczka.Responses;

internal sealed class PointsResponse
{
    public required IReadOnlyList<AccessPoint> Points { get; init; }
}
