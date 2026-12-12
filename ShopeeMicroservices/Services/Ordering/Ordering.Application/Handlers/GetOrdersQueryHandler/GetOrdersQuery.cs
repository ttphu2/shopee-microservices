using Infrastructure.Abstractions.Messaging;
using Infrastructure.Pagination;
using Ordering.Application.DTOs;

namespace Ordering.Application.Handlers.GetOrdersQueryHandler
{
    public record GetOrdersQuery(PaginationRequest Pagination) : IQuery<PaginatedResult<OrderDto>>;
}
