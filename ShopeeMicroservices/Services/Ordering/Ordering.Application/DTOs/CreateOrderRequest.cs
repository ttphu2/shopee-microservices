namespace Ordering.Application.DTOs
{
    public record CreateOrderRequest(
        Guid CustomerId,
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment,
        List<CreateOrderItemDto> Items);
}
