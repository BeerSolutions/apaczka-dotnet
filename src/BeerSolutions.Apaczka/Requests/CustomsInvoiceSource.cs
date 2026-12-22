namespace BeerSolutions.Apaczka.Requests;

public enum CustomsInvoiceSource
{
    /// <summary>The invoice is attached under <see cref="CustomsDocumentKind.Invoice"/>.</summary>
    Uploaded = 0,

    /// <summary>Apaczka generates the invoice from the declared items.</summary>
    Generated = 1,
}
