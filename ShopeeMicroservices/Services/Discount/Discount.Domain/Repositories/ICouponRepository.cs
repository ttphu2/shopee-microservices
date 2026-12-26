using Discount.Domain.Entities;

namespace Discount.Domain.Repositories;

// Expected outcomes are return values; only database failures throw.
public interface ICouponRepository
{
    // SKUs without a coupon are left out.
    Task<List<Coupon>> GetBySkuCodesAsync(IReadOnlyList<string> skuCodes, CancellationToken cancellationToken = default);

    // True when a coupon other than exceptId already has the SKU.
    Task<bool> ExistsBySkuCodeAsync(string skuCode, int? exceptId = null, CancellationToken cancellationToken = default);

    // Saved, or SkuCodeTaken when a concurrent request took the SKU first.
    Task<SaveCouponResult> AddAsync(Coupon coupon, CancellationToken cancellationToken = default);

    // Saved, NotFound when no coupon has coupon.Id, or SkuCodeTaken when a concurrent request took the SKU first.
    Task<SaveCouponResult> UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default);

    // Returns false when the SKU has no coupon.
    Task<bool> DeleteAsync(string skuCode, CancellationToken cancellationToken = default);
}
