using Discount.Application.DTOs;
using Discount.Application.Errors;
using Discount.Application.Mappers;
using Discount.Domain.Entities;
using Discount.Domain.Repositories;
using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;

namespace Discount.Application.Handlers.UpdateDiscountCommandHandler
{
    public class UpdateDiscountCommandHandler(ICouponRepository couponRepository)
        : ICommandHandler<UpdateDiscountCommand, CouponDto>
    {
        public async Task<Validation<CouponDto>> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
        {
            if (await couponRepository.ExistsBySkuCodeAsync(request.SkuCode, exceptId: request.Id, cancellationToken))
            {
                return DiscountErrors.CouponAlreadyExists(request.SkuCode);
            }

            var coupon = new Coupon
            {
                Id = request.Id,
                SkuCode = request.SkuCode,
                Description = request.Description,
                Amount = request.Amount
            };

            var result = await couponRepository.UpdateAsync(coupon, cancellationToken);

            return result switch
            {
                SaveCouponResult.NotFound => DiscountErrors.CouponNotFound,
                SaveCouponResult.SkuCodeTaken => DiscountErrors.CouponAlreadyExists(request.SkuCode),
                _ => coupon.ToDto()
            };
        }
    }
}
