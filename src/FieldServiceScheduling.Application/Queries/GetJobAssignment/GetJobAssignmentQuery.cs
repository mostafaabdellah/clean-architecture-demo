using MediatR;

namespace FieldServiceScheduling.Application.Queries.GetJobAssignment;

public sealed record GetJobAssignmentQuery(Guid JobAssignmentId) : IRequest<JobAssignmentDto?>;

public sealed record JobAssignmentDto(
    Guid Id,
    string Description,
    string ServiceAddress,
    DateTimeOffset SlotStart,
    DateTimeOffset SlotEnd,
    string Status,
    Guid? AssignedTechnicianId,
    DateTimeOffset? CompletedAt,
    DateTimeOffset CreatedAt);
