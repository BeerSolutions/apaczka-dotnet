namespace BeerSolutions.Apaczka.Requests;

public sealed class OrderAddresses
{
    public required Address Sender { get; init; }

    public required Address Receiver { get; init; }
}
