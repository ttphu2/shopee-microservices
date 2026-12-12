using Ordering.Domain.Enums;

namespace Ordering.Application.DTOs
{
    public record OrderDto(
        Guid Id,
        Guid CustomerId,
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment,
        OrderStatus Status,
        List<OrderItemDto> Items,
        decimal TotalPrice,
        DateTime CreatedAt,
        DateTime? LastModifiedAt);
}
