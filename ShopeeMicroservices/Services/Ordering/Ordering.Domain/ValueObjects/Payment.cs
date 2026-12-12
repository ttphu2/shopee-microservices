namespace Ordering.Domain.ValueObjects;

public sealed record Payment
{
    public string CardName { get; private init; } = default!;

    public string CardNumber { get; private init; } = default!;

    // MM/YY
    public string Expiration { get; private init; } = default!;

    public string Cvv { get; private init; } = default!;

    private Payment()
    {
    }

    public static Payment Of(string cardName, string cardNumber, string expiration, string cvv)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cardName);
        ArgumentException.ThrowIfNullOrWhiteSpace(cardNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(expiration);
        ArgumentException.ThrowIfNullOrWhiteSpace(cvv);

        return new Payment
        {
            CardName = cardName,
            CardNumber = cardNumber,
            Expiration = expiration,
            Cvv = cvv
        };
    }
}
