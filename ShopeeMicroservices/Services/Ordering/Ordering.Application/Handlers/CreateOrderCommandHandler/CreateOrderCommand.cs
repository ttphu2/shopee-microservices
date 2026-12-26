using Infrastructure.Abstractions.Messaging;
using Ordering.Application.DTOs;

namespace Ordering.Application.Handlers.CreateOrderCommandHandler
{
    public record CreateOrderCommand(
        Guid CustomerId,
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment,
        List<CreateOrderCommandItem> Items
    ) : ICommand<OrderDto>;
}
