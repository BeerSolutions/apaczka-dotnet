namespace BeerSolutions.Apaczka.Requests;

public sealed class Address
{
    public required string Name { get; init; }

    public string? ContactPerson { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public required string Line1 { get; init; }

    public string? Line2 { get; init; }

    public required string PostalCode { get; init; }

    public required string City { get; init; }

    /// <summary>ISO 3166-1 alpha-2.</summary>
    public required string CountryCode { get; init; }

    /// <summary>Required for some countries, such as the US.</summary>
    public string? StateCode { get; init; }

    public bool? IsResidential { get; init; }

    /// <summary>
    /// Point ID from <see cref="IApaczkaClient.GetPointsAsync"/>: the drop-off point on the sender,
    /// the delivery point on the receiver.
    /// </summary>
    public string? ForeignAddressId { get; init; }

    public string? ForeignAddressSubtype { get; init; }
}
