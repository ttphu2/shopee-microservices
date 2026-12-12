namespace Ordering.Domain.Abstractions;

public abstract class Entity : IEntity
{
    // Set by the persistence layer when the entity is saved.
    public DateTime CreatedAt { get; private set; }

    public DateTime? LastModifiedAt { get; private set; }
}

public abstract class Entity<TId> : Entity, IEntity<TId>
{
    public TId Id { get; protected init; } = default!;
}
