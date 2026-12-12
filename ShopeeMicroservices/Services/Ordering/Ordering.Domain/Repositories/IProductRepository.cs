using Ordering.Domain.Entities;

namespace Ordering.Domain.Repositories;

public interface IProductRepository
{
    // Every product with one of the SKU codes, whatever its product id.
    Task<IReadOnlyList<Product>> GetBySkuCodesAsync(IEnumerable<string> skuCodes, CancellationToken cancellationToken = default);
}
