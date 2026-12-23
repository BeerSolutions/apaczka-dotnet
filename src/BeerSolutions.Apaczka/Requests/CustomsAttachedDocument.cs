namespace BeerSolutions.Apaczka.Requests;

public sealed class CustomsAttachedDocument
{
    public CustomsAttachedDocumentType Type { get; init; } = CustomsAttachedDocumentType.Invoice;

    /// <summary>Document number, such as the invoice number.</summary>
    public required string Number { get; init; }
}
