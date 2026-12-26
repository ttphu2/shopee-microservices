using Basket.Domain.Entities;
using Infrastructure.Errors;

namespace Basket.Application.Abstractions.Discount;

public static class DiscountServiceExtensions
{
    // Sets the current discount of every item (0 without a coupon), or of none when the lookup fails.
    public static async Task<ValidationOutcome> ApplyDiscountsAsync(
        this IDiscountService discountService,
        ShoppingCart basket,
        CancellationToken cancellationToken = default)
    {
        if (basket.Items.Count == 0)
        {
            return ValidationOutcome.Success();
        }

        var discounts = await discountService.GetDiscountAmountsAsync(basket.Items.Select(item => item.SkuCode), cancellationToken);

        if (!discounts.IsSuccessful)
        {
            return new ValidationOutcome(discounts.ValidationMessages!);
        }

        foreach (var item in basket.Items)
        {
            item.ApplyDiscount(discounts.Result!.GetValueOrDefault(item.SkuCode));
        }

        return ValidationOutcome.Success();
    }
}
