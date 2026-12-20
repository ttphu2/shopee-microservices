namespace Infrastructure.Messaging.Events;

// Published by Basket on checkout; carries everything Ordering needs to create the order.
public record BasketCheckoutEvent : IntegrationEvent
{
    public string UserName { get; init; } = default!;

    public Guid CustomerId { get; init; }

    public decimal TotalPrice { get; init; }

    public CheckoutAddress ShippingAddress { get; init; } = default!;

    public CheckoutAddress BillingAddress { get; init; } = default!;

    public CheckoutPayment Payment { get; init; } = default!;

    public IReadOnlyList<CheckoutItem> Items { get; init; } = [];
}
