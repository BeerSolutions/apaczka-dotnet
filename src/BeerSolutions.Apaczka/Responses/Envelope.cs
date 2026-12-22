using System.Text.Json;

namespace BeerSolutions.Apaczka.Responses;

internal sealed class Envelope
{
    public required int Status { get; init; }

    public string? Message { get; init; }

    public JsonElement Response { get; init; }
}
