using Discount.Application.DTOs;
using Infrastructure.Abstractions.Messaging;

namespace Discount.Application.Handlers.GetDiscountsQueryHandler
{
    public record GetDiscountsQuery(IReadOnlyList<string> SkuCodes) : IQuery<List<CouponDto>>;
}
