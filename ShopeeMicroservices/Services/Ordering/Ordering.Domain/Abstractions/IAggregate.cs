namespace Ordering.Domain.Abstractions;

public interface IAggregate<out TId> : IAggregate, IEntity<TId>
{
}

public interface IAggregate : IEntity
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }

    IDomainEvent[] ClearDomainEvents();
}
