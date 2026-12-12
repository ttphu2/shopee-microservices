using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entities;
using Ordering.Domain.Repositories;
using Ordering.Infrastructure.Data;

namespace Ordering.Infrastructure.Repositories
{
    public class ProductRepository(OrderingDbContext dbContext) : IProductRepository
    {
        public async Task<IReadOnlyList<Product>> GetBySkuCodesAsync(IEnumerable<string> skuCodes, CancellationToken cancellationToken = default)
        {
            var codes = skuCodes.Distinct().ToList();

            return await dbContext.Products
                .AsNoTracking()
                .Where(product => codes.Contains(product.SkuCode))
                .ToListAsync(cancellationToken);
        }
    }
}
