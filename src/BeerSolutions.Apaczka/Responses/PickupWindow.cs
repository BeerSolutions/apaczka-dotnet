using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class PickupWindow
{
    /// <summary>Carrier or carrier product, such as DPD or UPS_STANDARD. Not a service ID.</summary>
    public string? Service { get; init; }

    [JsonPropertyName("timefrom")]
    public TimeOnly? From { get; init; }

    [JsonPropertyName("timeto")]
    public TimeOnly? To { get; init; }

    /// <summary>Not described by the API; appears to be the shortest accepted pickup window in hours.</summary>
    public decimal? Interval { get; init; }
}
