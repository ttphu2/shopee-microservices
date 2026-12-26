using Ordering.Domain.Abstractions;
using Ordering.Domain.Enums;
using Ordering.Domain.Events;
using Ordering.Domain.Exceptions;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Entities;

public class Order : Aggregate<OrderId>
{
    private readonly List<OrderItem> _orderItems = [];

    public IReadOnlyList<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public CustomerId CustomerId { get; private set; }

    public Address ShippingAddress { get; private set; } = default!;

    public Address BillingAddress { get; private set; } = default!;

    public Payment Payment { get; private set; } = default!;

    public OrderStatus Status { get; private set; }

    public decimal TotalPrice => _orderItems.Sum(item => item.FinalPrice * item.Quantity);

    public bool IsClosed => Status is OrderStatus.Completed or OrderStatus.Cancelled;

    private Order()
    {
    }

    public static Order Create(CustomerId customerId, Address shippingAddress, Address billingAddress, Payment payment)
    {
        if (customerId.Value == Guid.Empty)
        {
            throw new ArgumentException("A customer id is required.", nameof(customerId));
        }

        ArgumentNullException.ThrowIfNull(shippingAddress);
        ArgumentNullException.ThrowIfNull(billingAddress);
        ArgumentNullException.ThrowIfNull(payment);

        var order = new Order
        {
            Id = OrderId.New(),
            CustomerId = customerId,
            ShippingAddress = shippingAddress,
            BillingAddress = billingAddress,
            Payment = payment,
            Status = OrderStatus.Pending
        };

        order.AddDomainEvent(new OrderCreatedEvent(order));

        return order;
    }

    // The product's current name and price are copied into the item.
    public void AddItem(Product product, int quantity, decimal discount = 0m)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (_orderItems.Any(item => item.ProductId == product.ProductId && item.SkuCode == product.SkuCode))
        {
            throw new DomainException($"Order {Id.Value} already contains product '{product.ProductId}' SKU '{product.SkuCode}'.");
        }

        _orderItems.Add(new OrderItem(Id, product.ProductId, product.SkuCode, product.Name, product.Price, discount, quantity));
    }

    public void Update(Address shippingAddress, Address billingAddress, Payment payment, OrderStatus status)
    {
        ArgumentNullException.ThrowIfNull(shippingAddress);
        ArgumentNullException.ThrowIfNull(billingAddress);
        ArgumentNullException.ThrowIfNull(payment);

        if (IsClosed)
        {
            throw new DomainException($"Order {Id.Value} is {Status} and can no longer be changed.");
        }

        ShippingAddress = shippingAddress;
        BillingAddress = billingAddress;
        Payment = payment;
        Status = status;

        AddDomainEvent(new OrderUpdatedEvent(this));
    }
}
