using FluentValidation;
using Ordering.Application.Handlers.UpdateOrderCommandHandler;

namespace Ordering.Application.Validators
{
    public sealed class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.ShippingAddress).NotNull().SetValidator(new AddressDtoValidator());
            RuleFor(x => x.BillingAddress).NotNull().SetValidator(new AddressDtoValidator());
            RuleFor(x => x.Payment).NotNull().SetValidator(new PaymentDtoValidator());
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}
