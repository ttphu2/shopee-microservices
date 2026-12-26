using Infrastructure.Errors;

namespace Basket.Application.Abstractions.Discount;

public interface IDiscountService
{
    // Returns the coupon amount per unit for the SKU, 0 when it has no coupon,
    // or BasketErrors.DiscountUnavailable when the Discount service cannot answer.
    Task<Validation<decimal>> GetDiscountAmountAsync(string productId, string skuCode, CancellationToken cancellationToken = default);
}
