namespace BeerSolutions.Apaczka;

/// <summary>No response arrived. A write may still have taken effect.</summary>
public sealed class ApaczkaTransportException : ApaczkaException
{
    internal ApaczkaTransportException(string endpoint, bool isTimeout, Exception innerException)
        : base(isTimeout ? $"Apaczka {endpoint} timed out." : $"Apaczka {endpoint} could not be reached.", innerException)
    {
        IsTimeout = isTimeout;
    }

    public bool IsTimeout { get; }
}
