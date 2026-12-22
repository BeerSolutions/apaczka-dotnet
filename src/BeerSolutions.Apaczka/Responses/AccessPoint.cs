using System.Text.Json;
using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class AccessPoint
{
    public string? Type { get; init; }

    public string? Subtype { get; init; }

    public string? Name { get; init; }

    /// <summary>Goes into <see cref="Requests.Address.ForeignAddressId"/>.</summary>
    public string? ForeignAddressId { get; init; }

    [JsonConverter(typeof(EmptyArrayAsNullConverter<AccessPointAddress>))]
    public AccessPointAddress? Address { get; init; }

    public string? ImageUrl { get; init; }

    /// <summary>The format varies by carrier, from a plain string to an object.</summary>
    public JsonElement? OpenHours { get; init; }

    [JsonPropertyName("option_cod")]
    public bool SupportsCashOnDelivery { get; init; }

    [JsonPropertyName("option_send")]
    public bool SupportsSending { get; init; }

    [JsonPropertyName("option_deliver")]
    public bool SupportsDelivery { get; init; }

    public string? AdditionalInfo { get; init; }

    public decimal? Distance { get; init; }
}
