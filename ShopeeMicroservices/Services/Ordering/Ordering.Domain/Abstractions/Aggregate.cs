namespace Ordering.Domain.Abstractions;

public abstract class Aggregate : Entity, IAggregate
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public IDomainEvent[] ClearDomainEvents()
    {
        var domainEvents = _domainEvents.ToArray();
        _domainEvents.Clear();

        return domainEvents;
    }

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}

public abstract class Aggregate<TId> : Aggregate, IAggregate<TId>
{
    public TId Id { get; protected init; } = default!;
}
