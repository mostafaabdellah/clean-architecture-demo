using FieldServiceScheduling.Application.Queries.GetJobAssignment;
using FieldServiceScheduling.Domain.Ports;
using MediatR;

namespace FieldServiceScheduling.Application.Queries.GetAllJobs;

public sealed class GetAllJobsQueryHandler(IJobAssignmentRepository jobRepository)
    : IRequestHandler<GetAllJobsQuery, IReadOnlyList<JobAssignmentDto>>
{
    public async Task<IReadOnlyList<JobAssignmentDto>> Handle(
        GetAllJobsQuery request,
        CancellationToken cancellationToken)
    {
        var jobs = await jobRepository.GetAllAsync(cancellationToken);

        return jobs.Select(job => new JobAssignmentDto(
            job.Id.Value,
            job.Description,
            job.ServiceAddress.ToString(),
            job.ScheduledSlot.Start,
            job.ScheduledSlot.End,
            job.Status.ToString(),
            job.AssignedTechnicianId?.Value,
            job.CompletedAt,
            job.CreatedAt)).ToList().AsReadOnly();
    }
}
