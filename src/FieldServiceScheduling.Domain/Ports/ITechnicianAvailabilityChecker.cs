using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Ports;

public interface ITechnicianAvailabilityChecker
{
    Task<bool> IsAvailableAsync(TechnicianId technicianId, TimeSlot slot, CancellationToken ct = default);
}
