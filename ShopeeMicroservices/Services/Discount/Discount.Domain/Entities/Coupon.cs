namespace Discount.Domain.Entities;

// A discount for one SKU (the same SkuCode Basket items carry); not checked against ProductCatalog.
public class Coupon
{
    public int Id { get; set; }

    public string SkuCode { get; set; } = default!;

    public string Description { get; set; } = default!;

    public decimal Amount { get; set; }
}
