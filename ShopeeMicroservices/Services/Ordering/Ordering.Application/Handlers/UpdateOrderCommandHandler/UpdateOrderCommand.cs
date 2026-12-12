using Infrastructure.Abstractions.Messaging;
using Ordering.Application.DTOs;
using Ordering.Domain.Enums;

namespace Ordering.Application.Handlers.UpdateOrderCommandHandler
{
    public record UpdateOrderCommand(
        Guid Id,
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment,
        OrderStatus Status
    ) : ICommand<OrderDto>;
}
