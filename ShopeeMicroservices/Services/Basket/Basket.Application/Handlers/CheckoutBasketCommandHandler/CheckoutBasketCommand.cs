using Basket.Application.DTOs;
using Infrastructure.Abstractions.Messaging;

namespace Basket.Application.Handlers.CheckoutBasketCommandHandler
{
    public record CheckoutBasketCommand(
        string UserName,
        Guid CustomerId,
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment
    ) : ICommand;
}
