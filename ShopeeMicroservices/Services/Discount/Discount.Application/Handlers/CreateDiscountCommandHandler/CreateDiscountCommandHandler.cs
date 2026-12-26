using Discount.Application.DTOs;
using Discount.Application.Errors;
using Discount.Application.Mappers;
using Discount.Domain.Entities;
using Discount.Domain.Repositories;
using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;

namespace Discount.Application.Handlers.CreateDiscountCommandHandler
{
    public class CreateDiscountCommandHandler(ICouponRepository couponRepository)
        : ICommandHandler<CreateDiscountCommand, CouponDto>
    {
        public async Task<Validation<CouponDto>> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            if (await couponRepository.ExistsBySkuCodeAsync(request.SkuCode, cancellationToken: cancellationToken))
            {
                return DiscountErrors.CouponAlreadyExists(request.SkuCode);
            }

            var coupon = new Coupon
            {
                SkuCode = request.SkuCode,
                Description = request.Description,
                Amount = request.Amount
            };

            var result = await couponRepository.AddAsync(coupon, cancellationToken);

            if (result == SaveCouponResult.SkuCodeTaken)
            {
                return DiscountErrors.CouponAlreadyExists(request.SkuCode);
            }

            return coupon.ToDto();
        }
    }
}
