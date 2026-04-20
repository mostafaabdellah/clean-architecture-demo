using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using MediatR;

namespace FieldServiceScheduling.Application.Queries.GetJobAssignment;

public sealed class GetJobAssignmentQueryHandler(IJobAssignmentRepository jobRepository)
    : IRequestHandler<GetJobAssignmentQuery, JobAssignmentDto?>
{
    public async Task<JobAssignmentDto?> Handle(
        GetJobAssignmentQuery request,
        CancellationToken cancellationToken)
    {
        var job = await jobRepository.GetByIdAsync(
            JobAssignmentId.From(request.JobAssignmentId), cancellationToken);

        if (job is null)
            return null;

        return new JobAssignmentDto(
            job.Id.Value,
            job.Description,
            job.ServiceAddress.ToString(),
            job.ScheduledSlot.Start,
            job.ScheduledSlot.End,
            job.Status.ToString(),
            job.AssignedTechnicianId?.Value,
            job.CompletedAt,
            job.CreatedAt);
    }
}
