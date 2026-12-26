using Ordering.Application.DTOs;
using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Mappers
{
    public static class OrderMapper
    {
        public static OrderDto ToDto(this Order order)
        {
            return new OrderDto(
                order.Id.Value,
                order.CustomerId.Value,
                order.ShippingAddress.ToDto(),
                order.BillingAddress.ToDto(),
                order.Payment.ToDto(),
                order.Status,
                order.OrderItems.Select(ToDto).ToList(),
                order.TotalPrice,
                order.CreatedAt,
                order.LastModifiedAt);
        }

        public static Address ToAddress(this AddressDto dto)
        {
            return Address.Of(
                dto.FirstName,
                dto.LastName,
                dto.EmailAddress,
                dto.AddressLine,
                dto.Country,
                dto.State,
                dto.ZipCode);
        }

        public static Payment ToPayment(this PaymentDto dto)
        {
            return Payment.Of(dto.CardName, dto.CardNumber, dto.Expiration, dto.Cvv);
        }

        private static AddressDto ToDto(this Address address)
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

        private static PaymentDto ToDto(this Payment payment)
        {
            return new PaymentDto(payment.CardName, payment.CardNumber, payment.Expiration, payment.Cvv);
        }

        private static OrderItemDto ToDto(OrderItem item)
        {
            return new OrderItemDto(
                item.ProductId,
                item.SkuCode,
                item.ProductName,
                item.Price,
                item.Discount,
                item.FinalPrice,
                item.Quantity);
        }
    }
}
