using Discount.Application.DTOs;
using Discount.Application.Handlers.CreateDiscountCommandHandler;
using Discount.Application.Handlers.DeleteDiscountCommandHandler;
using Discount.Application.Handlers.GetDiscountsQueryHandler;
using Discount.Application.Handlers.UpdateDiscountCommandHandler;

namespace Discount.Grpc.Mappers
{
    // Converts between the generated protobuf messages and the application's commands, queries and DTOs.
    public static class DiscountProtoMapper
    {
        private const decimal NanoFactor = 1_000_000_000m;

        public static GetDiscountsQuery ToQuery(this GetDiscountsRequest request)
        {
            return new GetDiscountsQuery(request.SkuCodes.ToList());
        }

        public static CreateDiscountCommand ToCommand(this CreateDiscountRequest request)
        {
            return new CreateDiscountCommand(request.SkuCode, request.Description, request.Amount.ToDecimal());
        }

        public static UpdateDiscountCommand ToCommand(this UpdateDiscountRequest request)
        {
            return new UpdateDiscountCommand(request.Id, request.SkuCode, request.Description, request.Amount.ToDecimal());
        }

        public static DeleteDiscountCommand ToCommand(this DeleteDiscountRequest request)
        {
            return new DeleteDiscountCommand(request.SkuCode);
        }

        public static GetDiscountsResponse ToResponse(this List<CouponDto> dtos)
        {
            var response = new GetDiscountsResponse();
            response.Coupons.AddRange(dtos.Select(ToResponse));

            return response;
        }

        public static CouponResponse ToResponse(this CouponDto dto)
        {
            return new CouponResponse
            {
                Id = dto.Id,
                SkuCode = dto.SkuCode,
                Description = dto.Description,
                Amount = dto.Amount.ToDecimalValue()
            };
        }

        // A missing amount becomes 0, which the validators reject.
        private static decimal ToDecimal(this DecimalValue? value)
        {
            return value is null ? 0m : value.Units + value.Nanos / NanoFactor;
        }

        private static DecimalValue ToDecimalValue(this decimal value)
        {
            var units = decimal.ToInt64(decimal.Truncate(value));

            return new DecimalValue
            {
                Units = units,
                Nanos = decimal.ToInt32((value - units) * NanoFactor)
            };
        }
    }
}
