namespace Infrastructure.Messaging.Events;

// ProductCatalog keys plus the basket's name and price; Ordering prices the order from its own Product table.
public record CheckoutItem(string ProductId, string SkuCode, string ProductName, decimal Price, int Quantity);
