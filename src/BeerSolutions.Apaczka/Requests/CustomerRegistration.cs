namespace BeerSolutions.Apaczka.Requests;

public sealed class CustomerRegistration
{
    public required string Login { get; init; }

    public required string Email { get; init; }

    public required string Password { get; init; }

    public required string Phone { get; init; }

    public string? Nip { get; init; }

    public string? CompanyName { get; init; }

    public string? PromoCode { get; init; }

    public string? CodBankAccountNumber { get; init; }
}
