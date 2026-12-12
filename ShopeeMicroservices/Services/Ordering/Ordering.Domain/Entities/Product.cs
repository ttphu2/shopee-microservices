using Ordering.Domain.Abstractions;

namespace Ordering.Domain.Entities;

// A sellable ProductCatalog SKU, identified by the composite key (ProductId, SkuCode).
public class Product : Aggregate
{
    // ProductCatalog product (SPU) id the SKU belongs to.
    public string ProductId { get; private set; } = default!;

    public string SkuCode { get; private set; } = default!;

    public string Name { get; private set; } = default!;

    public decimal Price { get; private set; }

    private Product()
    {
    }

    public static Product Create(string productId, string skuCode, string name, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        ArgumentException.ThrowIfNullOrWhiteSpace(skuCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        return new Product
        {
            ProductId = productId,
            SkuCode = skuCode,
            Name = name,
            Price = price
        };
    }
}
