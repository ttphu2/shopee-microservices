using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using Infrastructure.Pagination;
using Ordering.Application.DTOs;
using Ordering.Application.Mappers;
using Ordering.Domain.Repositories;

namespace Ordering.Application.Handlers.GetOrdersQueryHandler
{
    public class GetOrdersQueryHandler(IOrderRepository orderRepository)
        : IQueryHandler<GetOrdersQuery, PaginatedResult<OrderDto>>
    {
        public async Task<Validation<PaginatedResult<OrderDto>>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            var pagination = request.Pagination;

            if (!pagination.IsValid)
            {
                return Error.InvalidPagination;
            }

            var count = await orderRepository.CountAsync(cancellationToken);
            var orders = await orderRepository.GetPageAsync(pagination.PageIndex, pagination.PageSize, cancellationToken);

            return new PaginatedResult<OrderDto>(
                pagination.PageIndex,
                pagination.PageSize,
                count,
                orders.Select(order => order.ToDto()).ToList());
        }
    }
}
