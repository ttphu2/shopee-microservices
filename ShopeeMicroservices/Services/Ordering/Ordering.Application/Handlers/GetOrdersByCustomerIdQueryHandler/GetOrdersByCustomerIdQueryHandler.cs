using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using Ordering.Application.DTOs;
using Ordering.Application.Mappers;
using Ordering.Domain.Repositories;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Handlers.GetOrdersByCustomerIdQueryHandler
{
    public class GetOrdersByCustomerIdQueryHandler(IOrderRepository orderRepository)
        : IQueryHandler<GetOrdersByCustomerIdQuery, List<OrderDto>>
    {
        public async Task<Validation<List<OrderDto>>> Handle(GetOrdersByCustomerIdQuery request, CancellationToken cancellationToken)
        {
            var orders = await orderRepository.GetByCustomerIdAsync(CustomerId.Of(request.CustomerId), cancellationToken);

            return orders.Select(order => order.ToDto()).ToList();
        }
    }
}
