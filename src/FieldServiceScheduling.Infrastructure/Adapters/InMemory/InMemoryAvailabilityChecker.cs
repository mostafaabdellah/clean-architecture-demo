using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Infrastructure.Adapters.InMemory;

/// <summary>
/// Checks availability by scanning existing job assignments for the technician.
/// Used for local / test environments — swap with a real scheduling-service call in prod.
/// </summary>
public sealed class InMemoryAvailabilityChecker(IJobAssignmentRepository jobRepository)
    : ITechnicianAvailabilityChecker
{
    public async Task<bool> IsAvailableAsync(
        TechnicianId technicianId,
        TimeSlot slot,
        CancellationToken ct)
    {
        var allJobs = await jobRepository.GetAllAsync(ct);

        return !allJobs.Any(j =>
            j.AssignedTechnicianId == technicianId &&
            j.ScheduledSlot.Overlaps(slot));
    }
}
