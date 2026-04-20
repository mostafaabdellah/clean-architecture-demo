using FieldServiceScheduling.Domain.Common;
using FieldServiceScheduling.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace FieldServiceScheduling.Infrastructure.Adapters.ServiceBus;

/// <summary>
/// Stub adapter — replace body with Azure Service Bus / RabbitMQ SDK calls in production.
/// </summary>
public sealed class ServiceBusEventPublisherStub(ILogger<ServiceBusEventPublisherStub> logger)
    : ISchedulingEventPublisher
{
    public Task PublishAsync(DomainEvent domainEvent, CancellationToken ct)
    {
        logger.LogInformation(
            "[ServiceBus-Stub] Publishing {EventType} (id={EventId}) raised at {OccurredAt}",
            domainEvent.GetType().Name,
            domainEvent.EventId,
            domainEvent.OccurredAt);

        return Task.CompletedTask;
    }
}
