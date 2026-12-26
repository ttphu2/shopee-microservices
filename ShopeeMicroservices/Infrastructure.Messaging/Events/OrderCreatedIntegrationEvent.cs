namespace Infrastructure.Messaging.Events;

// Published by Ordering after an order is saved, for fulfillment. Card details are left out on purpose.
public record OrderCreatedIntegrationEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }

    public Guid CustomerId { get; init; }

    public string Status { get; init; } = default!;

    public decimal TotalPrice { get; init; }

    public CheckoutAddress ShippingAddress { get; init; } = default!;

    public IReadOnlyList<OrderedItem> Items { get; init; } = [];
}

public record OrderedItem(
    string ProductId,
    string SkuCode,
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Discount = 0m);
