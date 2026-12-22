using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Responses;

public sealed class Waybill
{
    /// <summary>Decoded label file.</summary>
    [JsonPropertyName("waybill")]
    public required ReadOnlyMemory<byte> Content { get; init; }

    /// <summary>File format, such as <c>pdf</c>.</summary>
    public string? Type { get; init; }
}
