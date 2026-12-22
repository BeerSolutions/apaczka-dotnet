namespace BeerSolutions.Apaczka.Responses;

public sealed class CustomerUser
{
    public int? Id { get; init; }

    public string? Login { get; init; }

    public string? Status { get; init; }

    public string? Email { get; init; }

    public string? PersonName { get; init; }

    public string? Phone { get; init; }

    public string? Language { get; init; }

    public bool IsMainUser { get; init; }
}
