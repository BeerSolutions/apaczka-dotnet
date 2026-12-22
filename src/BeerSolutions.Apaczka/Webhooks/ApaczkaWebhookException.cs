namespace BeerSolutions.Apaczka.Webhooks;

/// <summary>The webhook body is malformed or its signature does not match.</summary>
public sealed class ApaczkaWebhookException : ApaczkaException
{
    internal ApaczkaWebhookException(string message)
        : base(message)
    {
    }
}
