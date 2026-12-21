namespace Basket.Application.DTOs
{
    // Body of POST /basket/{userName}/checkout; the items come from the stored basket.
    public record CheckoutBasketRequest(
        Guid CustomerId,
        AddressDto ShippingAddress,
        AddressDto BillingAddress,
        PaymentDto Payment);
}
