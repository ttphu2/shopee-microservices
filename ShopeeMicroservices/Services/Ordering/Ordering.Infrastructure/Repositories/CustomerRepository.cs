using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entities;
using Ordering.Domain.Repositories;
using Ordering.Domain.ValueObjects;
using Ordering.Infrastructure.Data;

namespace Ordering.Infrastructure.Repositories
{
    public class CustomerRepository(OrderingDbContext dbContext) : ICustomerRepository
    {
        public async Task<Customer?> GetByIdAsync(CustomerId id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Customers
                .AsNoTracking()
                .SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);
        }
    }
}
