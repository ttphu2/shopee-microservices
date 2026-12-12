namespace Ordering.Domain.ValueObjects;

public readonly record struct CustomerId
{
    public Guid Value { get; }

    private CustomerId(Guid value)
    {
        Value = value;
    }

    public static CustomerId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("A customer id cannot be empty.", nameof(value));
        }

        return new CustomerId(value);
    }
}
