using Infrastructure.Abstractions.Messaging;

namespace Ordering.Application.Handlers.DeleteOrderCommandHandler
{
    public record DeleteOrderCommand(Guid Id) : ICommand;
}
