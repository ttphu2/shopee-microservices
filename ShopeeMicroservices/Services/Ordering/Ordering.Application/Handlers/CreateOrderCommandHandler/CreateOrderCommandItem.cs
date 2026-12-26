namespace Ordering.Application.Handlers.CreateOrderCommandHandler
{
    public record CreateOrderCommandItem(string ProductId, string SkuCode, int Quantity, decimal Discount = 0m);
}
