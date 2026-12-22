using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

public sealed class CustomsDocument
{
    /// <summary>PDF file content.</summary>
    [JsonPropertyName("base64")]
    public required ReadOnlyMemory<byte> Content { get; init; }

    [JsonPropertyName("fileName")]
    public string? FileName { get; init; }
}
