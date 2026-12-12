using Ordering.Domain.Enums;

namespace Ordering.Application.DTOs
{
    // Body of PUT /orders/{id}; the id comes from the route. Items cannot be changed.
    public record UpdateOrderRequest(
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment,
        OrderStatus Status);
}
