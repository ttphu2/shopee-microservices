namespace Basket.Application.DTOs
{
    // ProductId and SkuCode refer to ProductCatalog's ProductSpu.Id and ProductSku.SkuCode (not checked here).
    // Price is the unit price before any discount.
    public sealed record StoreBasketItemDto(
        string ProductId,
        string SkuCode,
        string ProductName,
        decimal Price,
        int Quantity
    );
}
