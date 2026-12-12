using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Events;

namespace Ordering.Application.EventHandlers
{
    public class OrderUpdatedEventHandler(ILogger<OrderUpdatedEventHandler> logger)
        : INotificationHandler<OrderUpdatedEvent>
    {
        public Task Handle(OrderUpdatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Domain event {DomainEvent} handled for order {OrderId}",
                nameof(OrderUpdatedEvent),
                notification.Order.Id.Value);

            return Task.CompletedTask;
        }
    }
}
