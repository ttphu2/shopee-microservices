namespace Ordering.Domain.ValueObjects;

public readonly record struct OrderId
{
    public Guid Value { get; }

    private OrderId(Guid value)
    {
        Value = value;
    }

    public static OrderId New() => new(Guid.CreateVersion7());

    public static OrderId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("An order id cannot be empty.", nameof(value));
        }

        return new OrderId(value);
    }
}
