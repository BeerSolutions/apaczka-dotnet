using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class CustomerAccount
{
    public int? CustomerId { get; init; }

    public string? CompanyName { get; init; }

    public bool IsCompany { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public string? Fax { get; init; }

    public string? ContactCode { get; init; }

    public string? Nip { get; init; }

    public string? Krs { get; init; }

    public string? Regon { get; init; }

    public string? Timezone { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<CustomerMarket>))]
    public CustomerMarket? Market { get; init; }

    public string? PaymentType { get; init; }

    public string? SubAccount { get; init; }

    public string? InvoicingPeriod { get; init; }

    public int? PaymentTimeInDays { get; init; }
}
