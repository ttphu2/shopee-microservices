using Ordering.Domain.Abstractions;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Entities;

// Part of the Order aggregate: created and changed only through Order.
public class OrderItem : Entity<OrderItemId>
{
    public OrderId OrderId { get; private set; }

    public string ProductId { get; private set; } = default!;

    public string SkuCode { get; private set; } = default!;

    public string ProductName { get; private set; } = default!;

    public decimal Price { get; private set; }

    public decimal Discount { get; private set; }

    public decimal FinalPrice => Price - Discount;

    public int Quantity { get; private set; }

    private OrderItem()
    {
    }

    internal OrderItem(OrderId orderId, string productId, string skuCode, string productName, decimal price, decimal discount, int quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        ArgumentException.ThrowIfNullOrWhiteSpace(skuCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
        ArgumentOutOfRangeException.ThrowIfNegative(discount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        Id = OrderItemId.New();
        OrderId = orderId;
        ProductId = productId;
        SkuCode = skuCode;
        ProductName = productName;
        Price = price;
        Discount = Math.Min(price, discount);
        Quantity = quantity;
    }
}
