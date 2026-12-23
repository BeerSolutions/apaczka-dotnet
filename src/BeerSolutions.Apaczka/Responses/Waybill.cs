using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class Waybill
{
    /// <summary>Decoded label file. Empty when <see cref="Type"/> is <c>custom</c>: the carrier issues no label through the API.</summary>
    [JsonPropertyName("waybill")]
    public required byte[] Content { get; init; }

    /// <summary>File format, such as <c>pdf</c>, or <c>custom</c>.</summary>
    public string? Type { get; init; }
}
