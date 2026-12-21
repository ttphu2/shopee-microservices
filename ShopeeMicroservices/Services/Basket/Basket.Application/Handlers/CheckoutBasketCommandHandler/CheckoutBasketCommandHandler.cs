using Basket.Application.Errors;
using Basket.Application.Mappers;
using Basket.Domain.Repositories;
using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using MassTransit;

namespace Basket.Application.Handlers.CheckoutBasketCommandHandler
{
    // Publishes BasketCheckoutEvent (Ordering creates the order from it), then deletes the basket.
    public class CheckoutBasketCommandHandler(IBasketRepository basketRepository, IPublishEndpoint publishEndpoint)
        : ICommandHandler<CheckoutBasketCommand>
    {
        public async Task<ValidationOutcome> Handle(CheckoutBasketCommand request, CancellationToken cancellationToken)
        {
            var basket = await basketRepository.GetBasketAsync(request.UserName, cancellationToken);

            if (basket is null)
            {
                return Error.NotFound;
            }

            if (basket.Items.Count == 0)
            {
                return BasketErrors.BasketEmpty;
            }

            await publishEndpoint.Publish(basket.ToCheckoutEvent(request), cancellationToken);

            await basketRepository.DeleteBasketAsync(request.UserName, cancellationToken);

            return ValidationOutcome.Success();
        }
    }
}
