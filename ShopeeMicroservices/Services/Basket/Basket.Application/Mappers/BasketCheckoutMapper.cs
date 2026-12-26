using Basket.Application.DTOs;
using Basket.Application.Handlers.CheckoutBasketCommandHandler;
using Basket.Domain.Entities;
using Infrastructure.Messaging.Events;

namespace Basket.Application.Mappers
{
    public static class BasketCheckoutMapper
    {
        public static BasketCheckoutEvent ToCheckoutEvent(this ShoppingCart basket, CheckoutBasketCommand command)
        {
            return new BasketCheckoutEvent
            {
                UserName = basket.UserName,
                CustomerId = command.CustomerId,
                TotalPrice = basket.TotalPrice,
                ShippingAddress = command.ShippingAddress.ToCheckoutAddress(),
                BillingAddress = command.BillingAddress.ToCheckoutAddress(),
                Payment = new CheckoutPayment(
                    command.Payment.CardName,
                    command.Payment.CardNumber,
                    command.Payment.Expiration,
                    command.Payment.Cvv),
                Items = basket.Items
                    .Select(item => new CheckoutItem(
                        item.ProductId,
                        item.SkuCode,
                        item.ProductName,
                        item.Price,
                        item.Quantity,
                        item.Discount ?? 0m))
                    .ToList()
            };
        }

        private static CheckoutAddress ToCheckoutAddress(this AddressDto address)
        {
            return new CheckoutAddress(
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
