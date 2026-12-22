namespace BeerSolutions.Apaczka.Responses;

public sealed class OrderPickup
{
    public string? Type { get; init; }

    public string? Date { get; init; }

    public string? HoursFrom { get; init; }

    public string? HoursTo { get; init; }

    public string? AddressId { get; init; }
}
