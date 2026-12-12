using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using Ordering.Application.Errors;
using Ordering.Domain.Abstractions;
using Ordering.Domain.Repositories;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Handlers.DeleteOrderCommandHandler
{
    public class DeleteOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        : ICommandHandler<DeleteOrderCommand>
    {
        public async Task<ValidationOutcome> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetByIdAsync(OrderId.Of(request.Id), cancellationToken);

            if (order is null)
            {
                return OrderErrors.OrderNotFound;
            }

            orderRepository.Remove(order);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ValidationOutcome.Success();
        }
    }
}
