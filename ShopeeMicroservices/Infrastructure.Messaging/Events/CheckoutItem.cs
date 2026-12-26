namespace Infrastructure.Messaging.Events;

// ProductCatalog keys plus the basket's name, unit price before discount and discount per unit.
// Ordering takes the price from its own Product table and subtracts Discount.
public record CheckoutItem(
    string ProductId,
    string SkuCode,
    string ProductName,
    decimal Price,
    int Quantity,
    decimal Discount = 0m);
