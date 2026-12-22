namespace BeerSolutions.Apaczka.Requests;

public sealed class CustomsItem
{
    public required string Name { get; init; }

    public required string Description { get; init; }

    /// <summary>Country of origin, ISO 3166-1 alpha-2.</summary>
    public required string MadeIn { get; init; }

    public required CustomsUnitType UnitType { get; init; }

    /// <summary>Grosze (1 PLN = 100).</summary>
    public required int UnitPrice { get; init; }

    /// <summary>Kilograms.</summary>
    public required decimal UnitWeight { get; init; }

    public required int Quantity { get; init; }

    public string? HsCode { get; init; }
}
