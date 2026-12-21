using Basket.Application.Handlers.CheckoutBasketCommandHandler;
using FluentValidation;

namespace Basket.Application.Validators
{
    public sealed class CheckoutBasketCommandValidator : AbstractValidator<CheckoutBasketCommand>
    {
        public CheckoutBasketCommandValidator()
        {
            RuleFor(x => x.UserName).NotEmpty();
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.ShippingAddress).NotNull().SetValidator(new AddressDtoValidator());
            RuleFor(x => x.BillingAddress).NotNull().SetValidator(new AddressDtoValidator());
            RuleFor(x => x.Payment).NotNull().SetValidator(new PaymentDtoValidator());
        }
    }
}
