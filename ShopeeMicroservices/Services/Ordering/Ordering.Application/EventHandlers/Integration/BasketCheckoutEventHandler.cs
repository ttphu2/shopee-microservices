using Infrastructure.Messaging.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Mappers;

namespace Ordering.Application.EventHandlers.Integration
{
    // Consumes Basket's checkout and creates the order through the same CreateOrderCommand as POST /orders.
    public class BasketCheckoutEventHandler(ISender sender, ILogger<BasketCheckoutEventHandler> logger)
        : IConsumer<BasketCheckoutEvent>
    {
        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            var checkout = context.Message;

            logger.LogInformation(
                "Integration event {IntegrationEvent} {EventId} received for user {UserName}",
                checkout.EventType,
                checkout.Id,
                checkout.UserName);

            var result = await sender.Send(checkout.ToCreateOrderCommand(), context.CancellationToken);

            // A rejected checkout (unknown customer or product, invalid data) would fail the same way on retry,
            // so it is logged rather than thrown back to the broker.
            if (!result.IsSuccessful)
            {
                logger.LogWarning(
                    "Checkout {EventId} for user {UserName} was rejected: {Errors}",
                    checkout.Id,
                    checkout.UserName,
                    string.Join("; ", result.ValidationMessages!.Errors.Select(error => $"{error.Code}: {error.Message}")));

                return;
            }

            logger.LogInformation(
                "Checkout {EventId} for user {UserName} created order {OrderId}",
                checkout.Id,
                checkout.UserName,
                result.Result!.Id);
        }
    }
}
