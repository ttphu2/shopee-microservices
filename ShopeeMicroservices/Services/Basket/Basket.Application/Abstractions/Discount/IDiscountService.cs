using Infrastructure.Errors;

namespace Basket.Application.Abstractions.Discount;

public interface IDiscountService
{
    // Returns the coupon amount per unit by SKU code; SKUs without a coupon are left out.
    // Fails with BasketErrors.DiscountUnavailable when the Discount service cannot answer.
    Task<Validation<Dictionary<string, decimal>>> GetDiscountAmountsAsync(
        IEnumerable<string> skuCodes,
        CancellationToken cancellationToken = default);
}
