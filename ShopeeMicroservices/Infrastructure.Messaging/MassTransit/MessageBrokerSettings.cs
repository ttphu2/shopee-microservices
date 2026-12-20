namespace Infrastructure.Messaging.MassTransit;

// Bound from the "MessageBroker" configuration section.
public class MessageBrokerSettings
{
    public const string SectionName = "MessageBroker";

    // e.g. amqp://localhost:5672
    public string Host { get; init; } = default!;

    public string UserName { get; init; } = default!;

    public string Password { get; init; } = default!;
}
