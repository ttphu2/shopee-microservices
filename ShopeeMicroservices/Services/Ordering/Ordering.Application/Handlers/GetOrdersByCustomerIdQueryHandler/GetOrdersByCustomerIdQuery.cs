using Infrastructure.Abstractions.Messaging;
using Ordering.Application.DTOs;

namespace Ordering.Application.Handlers.GetOrdersByCustomerIdQueryHandler
{
    public record GetOrdersByCustomerIdQuery(Guid CustomerId) : IQuery<List<OrderDto>>;
}
