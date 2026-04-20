using MediatR;

namespace FieldServiceScheduling.Application.Commands.CompleteJob;

public sealed record CompleteJobCommand(Guid JobAssignmentId) : IRequest<CompleteJobResult>;

public sealed record CompleteJobResult(
    Guid JobAssignmentId,
    string Status,
    DateTimeOffset CompletedAt);
