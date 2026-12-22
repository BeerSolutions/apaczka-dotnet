using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

/// <summary>The API does not document this response, so every member can be missing.</summary>
public sealed class CustomerProfile
{
    [JsonConverter(typeof(EmptyArrayAsNullConverter<CustomerAccount>))]
    public CustomerAccount? Account { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<CustomerUser>))]
    public CustomerUser? User { get; init; }

    [JsonPropertyName("balance_summary")]
    [JsonConverter(typeof(EmptyArrayAsNullConverter<CustomerBalance>))]
    public CustomerBalance? Balance { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<CustomerAddress>))]
    public CustomerAddress? CorrespondenceAddress { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<CustomerAddress>))]
    public CustomerAddress? InvoiceAddress { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<DefaultSenderAddress>))]
    public DefaultSenderAddress? DefaultSenderAddress { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<DefaultPackage>))]
    public DefaultPackage? DefaultPackage { get; init; }
}
