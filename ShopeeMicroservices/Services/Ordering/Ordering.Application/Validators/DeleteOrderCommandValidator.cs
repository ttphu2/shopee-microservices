using FluentValidation;
using Ordering.Application.Handlers.DeleteOrderCommandHandler;

namespace Ordering.Application.Validators
{
    public sealed class DeleteOrderCommandValidator : AbstractValidator<DeleteOrderCommand>
    {
        public DeleteOrderCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
