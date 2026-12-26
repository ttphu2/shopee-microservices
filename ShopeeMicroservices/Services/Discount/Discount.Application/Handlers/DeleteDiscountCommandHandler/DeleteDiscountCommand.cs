using Infrastructure.Abstractions.Messaging;

namespace Discount.Application.Handlers.DeleteDiscountCommandHandler
{
    public record DeleteDiscountCommand(string SkuCode) : ICommand;
}
