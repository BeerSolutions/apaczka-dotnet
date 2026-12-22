using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class DefaultSenderAddress
{
    public int? AddressBookId { get; init; }

    public string? Alias { get; init; }

    public string? Name { get; init; }

    public string? ContactPerson { get; init; }

    public string? Street { get; init; }

    public string? HouseNumber { get; init; }

    public string? FlatNumber { get; init; }

    public string? PostalCode { get; init; }

    public string? City { get; init; }

    public string? StateCode { get; init; }

    public string? CountryCode { get; init; }

    public string? Phone { get; init; }

    public string? Email { get; init; }

    [JsonPropertyName("sender_default")]
    public bool IsDefault { get; init; }
}
