using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entities;
using Ordering.Domain.Repositories;
using Ordering.Domain.ValueObjects;
using Ordering.Infrastructure.Data;

namespace Ordering.Infrastructure.Repositories
{
    public class OrderRepository(OrderingDbContext dbContext) : IOrderRepository
    {
        public async Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Orders
                .Include(order => order.OrderItems)
                .SingleOrDefaultAsync(order => order.Id == id, cancellationToken);
        }

        public async Task<long> CountAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.Orders.LongCountAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> GetPageAsync(int pageIndex, int pageSize, CancellationToken cancellationToken = default)
        {
            return await dbContext.Orders
                .AsNoTracking()
                .Include(order => order.OrderItems)
                .OrderByDescending(order => order.CreatedAt)
                .ThenBy(order => order.Id)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(CustomerId customerId, CancellationToken cancellationToken = default)
        {
            return await dbContext.Orders
                .AsNoTracking()
                .Include(order => order.OrderItems)
                .Where(order => order.CustomerId == customerId)
                .OrderByDescending(order => order.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public void Add(Order order)
        {
            dbContext.Orders.Add(order);
        }

        public void Remove(Order order)
        {
            dbContext.Orders.Remove(order);
        }
    }
}
