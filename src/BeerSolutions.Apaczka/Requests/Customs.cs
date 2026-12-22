using System.Text.Json.Serialization;

namespace BeerSolutions.Apaczka.Requests;

public sealed class Customs
{
    /// <summary>Required when <see cref="InvoiceSource"/> is <see cref="CustomsInvoiceSource.Generated"/>.</summary>
    public CustomsContentType? ContentType { get; init; }

    [JsonPropertyName("EORI_number")]
    public string? EoriNumber { get; init; }

    public CustomsInvoiceSource? InvoiceSource { get; init; }

    /// <summary>With <see cref="CustomsDocumentsForm.Paper"/> the API ignores <see cref="Documents"/>.</summary>
    public CustomsDocumentsForm? DocumentsForm { get; init; }

    /// <summary>Keyed by <see cref="CustomsDocumentKind"/>; any other key is an additional document.</summary>
    public IReadOnlyDictionary<string, CustomsDocument>? Documents { get; init; }
}
