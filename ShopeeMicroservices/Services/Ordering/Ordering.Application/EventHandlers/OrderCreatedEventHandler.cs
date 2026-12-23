using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using Ordering.Application.Mappers;
using Ordering.Domain.Events;

namespace Ordering.Application.EventHandlers
{
    // Runs after the order is saved; publishes OrderCreatedIntegrationEvent when the OrderFulfillment flag is on.
    public class OrderCreatedEventHandler(
        IPublishEndpoint publishEndpoint,
        IFeatureManager featureManager,
        ILogger<OrderCreatedEventHandler> logger)
        : INotificationHandler<OrderCreatedEvent>
    {
        public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Domain event {DomainEvent} handled for order {OrderId}",
                nameof(OrderCreatedEvent),
                notification.Order.Id.Value);

            if (!await featureManager.IsEnabledAsync(FeatureFlags.OrderFulfillment, cancellationToken))
            {
                return;
            }

            await publishEndpoint.Publish(notification.Order.ToOrderCreatedIntegrationEvent(), cancellationToken);
        }
    }
}
