using Basket.Application.DTOs;
using FluentValidation;

namespace Basket.Application.Validators
{
    // Same rules as Ordering's, so a checkout Ordering would reject never leaves Basket.
    internal sealed class PaymentDtoValidator : AbstractValidator<PaymentDto>
    {
        public PaymentDtoValidator()
        {
            RuleFor(x => x.CardName).NotEmpty();
            RuleFor(x => x.CardNumber).NotEmpty().CreditCard();
            RuleFor(x => x.Expiration).NotEmpty().Matches(@"^(0[1-9]|1[0-2])/\d{2}$");
            RuleFor(x => x.Cvv).NotEmpty().Matches(@"^\d{3,4}$");
        }
    }
}
