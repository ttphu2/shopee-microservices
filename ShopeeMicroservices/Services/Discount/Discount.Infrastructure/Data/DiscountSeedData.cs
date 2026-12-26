using Discount.Domain.Entities;

namespace Discount.Infrastructure.Data
{
    public static class DiscountSeedData
    {
        public static List<Coupon> CreateCoupons() =>
        [
            new() { SkuCode = "IPHONE-X-SG-64", Description = "iPhone X Space Gray 64GB discount", Amount = 50m },
            new() { SkuCode = "IPHONE-17-BK-256", Description = "iPhone 17 Black 256GB discount", Amount = 100m },
        ];
    }
}
