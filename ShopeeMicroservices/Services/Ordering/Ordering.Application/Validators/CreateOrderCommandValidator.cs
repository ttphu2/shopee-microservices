using FluentValidation;
using Ordering.Application.Handlers.CreateOrderCommandHandler;
using Ordering.Application.Resources;

namespace Ordering.Application.Validators
{
    public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.ShippingAddress).NotNull().SetValidator(new AddressDtoValidator());
            RuleFor(x => x.BillingAddress).NotNull().SetValidator(new AddressDtoValidator());
            RuleFor(x => x.Payment).NotNull().SetValidator(new PaymentDtoValidator());
            RuleFor(x => x.Items).NotEmpty();

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).NotEmpty();
                item.RuleFor(i => i.SkuCode).NotEmpty();
                item.RuleFor(i => i.Quantity).GreaterThan(0);
                item.RuleFor(i => i.Discount).GreaterThanOrEqualTo(0);
            });

            RuleFor(x => x.Items)
                .Must(items => items.Select(i => (i.ProductId, i.SkuCode)).Distinct().Count() == items.Count)
                .When(x => x.Items is not null)
                .WithMessage(_ => ServerMessages.ProductKeysNotUnique);
        }
    }
}
