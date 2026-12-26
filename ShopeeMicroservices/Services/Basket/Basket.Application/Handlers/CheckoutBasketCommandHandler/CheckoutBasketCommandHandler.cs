using Basket.Application.Abstractions.Discount;
using Basket.Application.Errors;
using Basket.Application.Mappers;
using Basket.Domain.Repositories;
using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using MassTransit;

namespace Basket.Application.Handlers.CheckoutBasketCommandHandler
{
    // Applies the current discounts, publishes BasketCheckoutEvent (Ordering creates the order from it), then deletes the basket.
    public class CheckoutBasketCommandHandler(
        IBasketRepository basketRepository,
        IDiscountService discountService,
        IPublishEndpoint publishEndpoint)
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

            var reviewedPrices = basket.Items.Select(item => item.FinalPrice).ToList();

            var discountOutcome = await discountService.ApplyDiscountsAsync(basket, cancellationToken);

            if (!discountOutcome.IsSuccessful)
            {
                return discountOutcome;
            }

            // The user must confirm the new prices: save them so the next review shows them.
            if (!basket.Items.Select(item => item.FinalPrice).SequenceEqual(reviewedPrices))
            {
                await basketRepository.StoreBasketAsync(basket, cancellationToken);

                return BasketErrors.PricesChanged;
            }

            await publishEndpoint.Publish(basket.ToCheckoutEvent(request), cancellationToken);

            await basketRepository.DeleteBasketAsync(request.UserName, cancellationToken);

            return ValidationOutcome.Success();
        }
    }
}
