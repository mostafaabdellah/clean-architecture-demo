using MediatR;

namespace FieldServiceScheduling.Application.Commands.AssignTechnician;

public sealed record AssignTechnicianCommand(
    Guid JobAssignmentId,
    Guid TechnicianId) : IRequest<AssignTechnicianResult>;

public sealed record AssignTechnicianResult(
    Guid JobAssignmentId,
    Guid TechnicianId,
    string Status);
