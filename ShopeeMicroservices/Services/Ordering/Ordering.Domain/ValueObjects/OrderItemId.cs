namespace Ordering.Domain.ValueObjects;

public readonly record struct OrderItemId
{
    public Guid Value { get; }

    private OrderItemId(Guid value)
    {
        Value = value;
    }

    public static OrderItemId New() => new(Guid.CreateVersion7());

    public static OrderItemId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("An order item id cannot be empty.", nameof(value));
        }

        return new OrderItemId(value);
    }
}
