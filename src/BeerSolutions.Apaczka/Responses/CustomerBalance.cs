namespace BeerSolutions.Apaczka.Responses;

/// <summary>Amounts exactly as sent by the API, which does not say whether they are in PLN or grosze.</summary>
public sealed class CustomerBalance
{
    public decimal? Balance { get; init; }

    public decimal? Costs { get; init; }

    public decimal? DisputedAmount { get; init; }

    public decimal? BalanceWithDisputedAmount { get; init; }

    public decimal? Saldo { get; init; }
}
