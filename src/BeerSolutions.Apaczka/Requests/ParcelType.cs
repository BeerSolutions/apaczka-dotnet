using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

[JsonConverter(typeof(JsonStringEnumConverter<ParcelType>))]
public enum ParcelType
{
    /// <summary>Paper documents in a courier envelope.</summary>
    [JsonStringEnumMemberName("LIST")]
    Letter,

    /// <summary>A box or a courier bag.</summary>
    [JsonStringEnumMemberName("PACZKA")]
    Package,

    /// <summary>120 x 80 cm.</summary>
    [JsonStringEnumMemberName("PALETA")]
    EuroPallet,

    /// <summary>60 x 80 cm.</summary>
    [JsonStringEnumMemberName("POLPALETA")]
    HalfPallet,

    /// <summary>60 x 40 cm.</summary>
    [JsonStringEnumMemberName("PALETA_60X40")]
    QuarterPallet,

    /// <summary>120 x 100 cm.</summary>
    [JsonStringEnumMemberName("PALETA_PRZEMYSLOWA")]
    IndustrialPallet,

    /// <summary>120 x 120 cm.</summary>
    [JsonStringEnumMemberName("PALETA_PRZEMYSLOWA_B")]
    IndustrialPalletB,
}
