namespace Ordering.Application.DTOs
{
    public record OrderItemDto(
        string ProductId,
        string SkuCode,
        string ProductName,
        decimal Price,
        decimal Discount,
        decimal FinalPrice,
        int Quantity);
}
