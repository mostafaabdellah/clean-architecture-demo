using FieldServiceScheduling.Domain.Common;

namespace FieldServiceScheduling.Domain.Ports;

public interface ISchedulingEventPublisher
{
    Task PublishAsync(DomainEvent domainEvent, CancellationToken ct = default);
}
