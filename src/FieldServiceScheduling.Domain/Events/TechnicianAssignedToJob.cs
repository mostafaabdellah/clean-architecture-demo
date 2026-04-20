using FieldServiceScheduling.Domain.Common;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Events;

public sealed record TechnicianAssignedToJob(
    JobAssignmentId JobAssignmentId,
    TechnicianId TechnicianId,
    TimeSlot ScheduledSlot) : DomainEvent;
