using Discount.Domain.Entities;
using Discount.Domain.Repositories;
using Discount.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Discount.Infrastructure.Repositories
{
    public class CouponRepository(DiscountDbContext dbContext) : ICouponRepository
    {
        public async Task<List<Coupon>> GetBySkuCodesAsync(IReadOnlyList<string> skuCodes, CancellationToken cancellationToken = default)
        {
            return await dbContext.Coupons
                .AsNoTracking()
                .Where(coupon => skuCodes.Contains(coupon.SkuCode))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsBySkuCodeAsync(string skuCode, int? exceptId = null, CancellationToken cancellationToken = default)
        {
            return await dbContext.Coupons
                .AnyAsync(coupon => coupon.SkuCode == skuCode && (exceptId == null || coupon.Id != exceptId), cancellationToken);
        }

        public async Task<SaveCouponResult> AddAsync(Coupon coupon, CancellationToken cancellationToken = default)
        {
            dbContext.Coupons.Add(coupon);

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (IsUniqueViolation(exception.InnerException))
            {
                return SaveCouponResult.SkuCodeTaken;
            }

            return SaveCouponResult.Saved;
        }

        public async Task<SaveCouponResult> UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default)
        {
            try
            {
                var updated = await dbContext.Coupons
                    .Where(existing => existing.Id == coupon.Id)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(existing => existing.SkuCode, coupon.SkuCode)
                        .SetProperty(existing => existing.Description, coupon.Description)
                        .SetProperty(existing => existing.Amount, coupon.Amount),
                        cancellationToken);

                return updated > 0 ? SaveCouponResult.Saved : SaveCouponResult.NotFound;
            }
            catch (PostgresException exception) when (IsUniqueViolation(exception))
            {
                return SaveCouponResult.SkuCodeTaken;
            }
        }

        public async Task<bool> DeleteAsync(string skuCode, CancellationToken cancellationToken = default)
        {
            var deleted = await dbContext.Coupons
                .Where(coupon => coupon.SkuCode == skuCode)
                .ExecuteDeleteAsync(cancellationToken);

            return deleted > 0;
        }

        private static bool IsUniqueViolation(Exception? exception)
        {
            return exception is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
        }
    }
}
