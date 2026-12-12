namespace Ordering.Application.DTOs
{
    // Name and price are taken from the Product, not from the request.
    public record CreateOrderItemDto(string ProductId, string SkuCode, int Quantity);
}
