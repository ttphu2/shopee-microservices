using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Events;

namespace Ordering.Application.EventHandlers
{
    public class OrderCreatedEventHandler(ILogger<OrderCreatedEventHandler> logger)
        : INotificationHandler<OrderCreatedEvent>
    {
        public Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Domain event {DomainEvent} handled for order {OrderId}",
                nameof(OrderCreatedEvent),
                notification.Order.Id.Value);

            return Task.CompletedTask;
        }
    }
}
