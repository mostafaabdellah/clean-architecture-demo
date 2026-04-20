using FieldServiceScheduling.Domain.Exceptions;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using MediatR;

namespace FieldServiceScheduling.Application.Commands.AssignTechnician;

public sealed class AssignTechnicianCommandHandler(
    IJobAssignmentRepository jobRepository,
    ITechnicianAvailabilityChecker availabilityChecker,
    ISchedulingEventPublisher eventPublisher)
    : IRequestHandler<AssignTechnicianCommand, AssignTechnicianResult>
{
    public async Task<AssignTechnicianResult> Handle(
        AssignTechnicianCommand request,
        CancellationToken cancellationToken)
    {
        var jobId = JobAssignmentId.From(request.JobAssignmentId);
        var technicianId = TechnicianId.From(request.TechnicianId);

        var job = await jobRepository.GetByIdAsync(jobId, cancellationToken)
            ?? throw new KeyNotFoundException($"Job {jobId} not found.");

        var isAvailable = await availabilityChecker.IsAvailableAsync(
            technicianId, job.ScheduledSlot, cancellationToken);

        if (!isAvailable)
            throw new TechnicianNotAvailableException(technicianId, job.ScheduledSlot);

        job.AssignTechnician(technicianId);
        await jobRepository.UpdateAsync(job, cancellationToken);

        foreach (var domainEvent in job.DomainEvents)
            await eventPublisher.PublishAsync(domainEvent, cancellationToken);

        job.ClearDomainEvents();

        return new AssignTechnicianResult(
            job.Id.Value,
            technicianId.Value,
            job.Status.ToString());
    }
}
