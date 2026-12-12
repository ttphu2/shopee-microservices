namespace Ordering.Domain.Abstractions;

public interface IEntity<out TId> : IEntity
{
    TId Id { get; }
}

public interface IEntity
{
    DateTime CreatedAt { get; }

    DateTime? LastModifiedAt { get; }
}
