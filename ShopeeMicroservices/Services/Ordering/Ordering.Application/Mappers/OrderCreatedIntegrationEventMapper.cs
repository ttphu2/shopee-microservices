using Infrastructure.Messaging.Events;
using Ordering.Domain.Entities;

namespace Ordering.Application.Mappers
{
    public static class OrderCreatedIntegrationEventMapper
    {
        public static OrderCreatedIntegrationEvent ToOrderCreatedIntegrationEvent(this Order order)
        {
            return new OrderCreatedIntegrationEvent
            {
                OrderId = order.Id.Value,
                CustomerId = order.CustomerId.Value,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                ShippingAddress = new CheckoutAddress(
                    order.ShippingAddress.FirstName,
                    order.ShippingAddress.LastName,
                    order.ShippingAddress.EmailAddress,
                    order.ShippingAddress.AddressLine,
                    order.ShippingAddress.Country,
                    order.ShippingAddress.State,
                    order.ShippingAddress.ZipCode),
                Items = order.OrderItems
                    .Select(item => new OrderedItem(
                        item.ProductId,
                        item.SkuCode,
                        item.ProductName,
                        item.Price,
                        item.Quantity,
                        item.Discount))
                    .ToList()
            };
        }
    }
}
