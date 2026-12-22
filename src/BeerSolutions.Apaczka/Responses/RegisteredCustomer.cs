namespace BeerSolutions.Apaczka.Responses;

/// <summary>API credentials of the new account.</summary>
public sealed class RegisteredCustomer
{
    public required string AppId { get; init; }

    public required string AppSecret { get; init; }
}
