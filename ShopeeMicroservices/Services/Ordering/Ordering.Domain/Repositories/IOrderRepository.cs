using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Repositories;

// Changes are written by IUnitOfWork.SaveChangesAsync.
public interface IOrderRepository
{
    // Tracked, with its items.
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default);

    Task<long> CountAsync(CancellationToken cancellationToken = default);

    // One page (zero-based index), newest first, with their items.
    Task<IReadOnlyList<Order>> GetPageAsync(int pageIndex, int pageSize, CancellationToken cancellationToken = default);

    // Newest first, with their items.
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(CustomerId customerId, CancellationToken cancellationToken = default);

    void Add(Order order);

    void Remove(Order order);
}
