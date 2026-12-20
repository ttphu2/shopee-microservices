using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Messaging.MassTransit;

public static class MessageBrokerExtensions
{
    // Registers MassTransit over RabbitMQ. Pass the assembly holding the service's consumers;
    // a publisher-only service passes none.
    public static IServiceCollection AddMessageBroker(
        this IServiceCollection services,
        IConfiguration configuration,
        Assembly? consumersAssembly = null)
    {
        var settings = configuration.GetSection(MessageBrokerSettings.SectionName).Get<MessageBrokerSettings>();

        if (settings is null || string.IsNullOrWhiteSpace(settings.Host))
        {
            throw new InvalidOperationException(
                $"Configuration section '{MessageBrokerSettings.SectionName}' with a Host is required.");
        }

        services.AddMassTransit(busConfigurator =>
        {
            // Queue names derived from consumer names, e.g. basket-checkout-event.
            busConfigurator.SetKebabCaseEndpointNameFormatter();

            if (consumersAssembly is not null)
            {
                busConfigurator.AddConsumers(consumersAssembly);
            }

            busConfigurator.UsingRabbitMq((context, rabbitConfigurator) =>
            {
                rabbitConfigurator.Host(new Uri(settings.Host), host =>
                {
                    host.Username(settings.UserName);
                    host.Password(settings.Password);
                });

                rabbitConfigurator.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
