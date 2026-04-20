using FieldServiceScheduling.Domain.Common;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Events;

public sealed record JobCompleted(
    JobAssignmentId JobAssignmentId,
    TechnicianId TechnicianId,
    DateTimeOffset CompletedAt) : DomainEvent;
