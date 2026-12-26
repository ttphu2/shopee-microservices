using Infrastructure.Messaging.Events;
using Ordering.Application.DTOs;
using Ordering.Application.Handlers.CreateOrderCommandHandler;

namespace Ordering.Application.Mappers
{
    public static class BasketCheckoutEventMapper
    {
        // The basket's names and prices are dropped: CreateOrder prices each item from Ordering's Product table,
        // minus the discount Basket confirmed at checkout.
        public static CreateOrderCommand ToCreateOrderCommand(this BasketCheckoutEvent checkout)
        {
            return new CreateOrderCommand(
                checkout.CustomerId,
                checkout.ShippingAddress.ToAddressDto(),
                checkout.BillingAddress.ToAddressDto(),
                new PaymentDto(
                    checkout.Payment.CardName,
                    checkout.Payment.CardNumber,
                    checkout.Payment.Expiration,
                    checkout.Payment.Cvv),
                checkout.Items
                    .Select(item => new CreateOrderCommandItem(item.ProductId, item.SkuCode, item.Quantity, item.Discount))
                    .ToList());
        }

        private static AddressDto ToAddressDto(this CheckoutAddress address)
        {
            return new AddressDto(
                address.FirstName,
                address.LastName,
                address.EmailAddress,
                address.AddressLine,
                address.Country,
                address.State,
                address.ZipCode);
        }
    }
}
