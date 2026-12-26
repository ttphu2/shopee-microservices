using Discount.Application.DTOs;
using Discount.Application.Mappers;
using Discount.Domain.Repositories;
using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;

namespace Discount.Application.Handlers.GetDiscountsQueryHandler
{
    // Returns only the coupons that exist; a SKU without a coupon is not an error.
    public class GetDiscountsQueryHandler(ICouponRepository couponRepository)
        : IQueryHandler<GetDiscountsQuery, List<CouponDto>>
    {
        public async Task<Validation<List<CouponDto>>> Handle(GetDiscountsQuery request, CancellationToken cancellationToken)
        {
            var coupons = await couponRepository.GetBySkuCodesAsync(request.SkuCodes, cancellationToken);

            return coupons.Select(coupon => coupon.ToDto()).ToList();
        }
    }
}
