using Basket.Domain.Entities;
using Infrastructure.Errors;

namespace Basket.Application.Abstractions.Discount;

public static class DiscountServiceExtensions
{
    // Looks up the current coupon of every item. Stops at the first failure, leaving the remaining items unchanged.
    public static async Task<ValidationOutcome> ApplyDiscountsAsync(
        this IDiscountService discountService,
        ShoppingCart basket,
        CancellationToken cancellationToken = default)
    {
        foreach (var item in basket.Items)
        {
            var discount = await discountService.GetDiscountAmountAsync(item.ProductId, item.SkuCode, cancellationToken);

            if (!discount.IsSuccessful)
            {
                return new ValidationOutcome(discount.ValidationMessages!);
            }

            item.ApplyDiscount(discount.Result);
        }

        return ValidationOutcome.Success();
    }
}
