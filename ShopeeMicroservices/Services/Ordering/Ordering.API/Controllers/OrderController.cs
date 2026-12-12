using Infrastructure.Errors;
using Infrastructure.Pagination;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ordering.Application.DTOs;
using Ordering.Application.Handlers.CreateOrderCommandHandler;
using Ordering.Application.Handlers.DeleteOrderCommandHandler;
using Ordering.Application.Handlers.GetOrdersByCustomerIdQueryHandler;
using Ordering.Application.Handlers.GetOrdersQueryHandler;
using Ordering.Application.Handlers.UpdateOrderCommandHandler;
using System.Net.Mime;

namespace Ordering.API.Controllers
{
    [Route("orders")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public class OrderController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public Task<Validation<PaginatedResult<OrderDto>>> GetOrders(
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PaginationRequest.DefaultPageSize,
            CancellationToken cancellationToken = default)
        {
            return sender.Send(new GetOrdersQuery(new PaginationRequest(pageIndex, pageSize)), cancellationToken);
        }

        [HttpGet("customer/{customerId:guid}")]
        public Task<Validation<List<OrderDto>>> GetOrdersByCustomerId([FromRoute] Guid customerId, CancellationToken cancellationToken)
        {
            return sender.Send(new GetOrdersByCustomerIdQuery(customerId), cancellationToken);
        }

        [HttpPost]
        public Task<Validation<OrderDto>> CreateOrder(
            [FromBody] CreateOrderRequest createOrderRequest,
            CancellationToken cancellationToken)
        {
            var command = createOrderRequest.Adapt<CreateOrderCommand>();

            return sender.Send(command, cancellationToken);
        }

        [HttpPut("{id:guid}")]
        public Task<Validation<OrderDto>> UpdateOrder(
            [FromRoute] Guid id,
            [FromBody] UpdateOrderRequest updateOrderRequest,
            CancellationToken cancellationToken)
        {
            var command = updateOrderRequest.Adapt<UpdateOrderCommand>() with { Id = id };

            return sender.Send(command, cancellationToken);
        }

        [HttpDelete("{id:guid}")]
        public Task<ValidationOutcome> DeleteOrder([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            return sender.Send(new DeleteOrderCommand(id), cancellationToken);
        }
    }
}
