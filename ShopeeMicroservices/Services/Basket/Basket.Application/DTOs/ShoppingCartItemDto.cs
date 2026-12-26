namespace Basket.Application.DTOs
{
    // Discount is null when the Discount service could not be asked.
    public sealed record ShoppingCartItemDto(
        string ProductId,
        string SkuCode,
        string ProductName,
        decimal Price,
        decimal? Discount,
        decimal FinalPrice,
        int Quantity
    );
}
