namespace BeerSolutions.Apaczka.Responses;

public sealed class OrderAddress
{
    public string? Name { get; init; }

    public string? ContactPerson { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public string? Line1 { get; init; }

    public string? Line2 { get; init; }

    public string? PostalCode { get; init; }

    public string? City { get; init; }

    public string? CountryCode { get; init; }

    public string? StateCode { get; init; }

    public string? ForeignAddressId { get; init; }
}
