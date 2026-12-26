namespace Discount.Application.DTOs
{
    public record CouponDto(int Id, string SkuCode, string Description, decimal Amount);
}
