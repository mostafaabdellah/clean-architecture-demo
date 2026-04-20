using FieldServiceScheduling.Application.Queries.GetJobAssignment;
using MediatR;

namespace FieldServiceScheduling.Application.Queries.GetAllJobs;

public sealed record GetAllJobsQuery : IRequest<IReadOnlyList<JobAssignmentDto>>;
