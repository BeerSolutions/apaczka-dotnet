namespace BeerSolutions.Apaczka;

public abstract class ApaczkaException : Exception
{
    private protected ApaczkaException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
