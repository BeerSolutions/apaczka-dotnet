namespace BeerSolutions.Apaczka.Responses;

public sealed class AccessPointAddress
{
    public string? Line1 { get; init; }

    public string? Line2 { get; init; }

    public string? Street { get; init; }

    public string? HouseNumber { get; init; }

    public string? FlatNumber { get; init; }

    public string? PostalCode { get; init; }

    public string? City { get; init; }

    public string? StateCode { get; init; }

    public string? CountryCode { get; init; }

    public decimal? Longitude { get; init; }

    public decimal? Latitude { get; init; }
}
