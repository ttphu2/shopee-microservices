using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using Ordering.Application.DTOs;
using Ordering.Application.Errors;
using Ordering.Application.Mappers;
using Ordering.Domain.Abstractions;
using Ordering.Domain.Repositories;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Handlers.UpdateOrderCommandHandler
{
    public class UpdateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        : ICommandHandler<UpdateOrderCommand, OrderDto>
    {
        public async Task<Validation<OrderDto>> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetByIdAsync(OrderId.Of(request.Id), cancellationToken);

            if (order is null)
            {
                return OrderErrors.OrderNotFound;
            }

            if (order.IsClosed)
            {
                return OrderErrors.OrderClosed(order.Status);
            }

            order.Update(
                request.ShippingAddress.ToAddress(),
                request.BillingAddress.ToAddress(),
                request.Payment.ToPayment(),
                request.Status);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return order.ToDto();
        }
    }
}
