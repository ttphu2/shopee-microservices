namespace Infrastructure.Messaging.Events;

// Base for events published to other services through the message broker.
public abstract record IntegrationEvent
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

    public string EventType => GetType().Name;
}
