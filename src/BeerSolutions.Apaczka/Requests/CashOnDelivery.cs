using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

public sealed class CashOnDelivery
{
    /// <summary>Grosze (1 PLN = 100).</summary>
    public required int Amount { get; init; }

    public string? Currency { get; init; }

    /// <summary>Payout account number. Use either this or <see cref="BankAccountId"/>.</summary>
    [JsonPropertyName("bankaccount")]
    public string? BankAccount { get; init; }

    /// <summary>ID of an account saved in the Apaczka panel.</summary>
    [JsonPropertyName("bankaccount_id")]
    public int? BankAccountId { get; init; }
}
