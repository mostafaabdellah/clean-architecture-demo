using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using MediatR;

namespace FieldServiceScheduling.Application.Commands.CompleteJob;

public sealed class CompleteJobCommandHandler(
    IJobAssignmentRepository jobRepository,
    ISchedulingEventPublisher eventPublisher)
    : IRequestHandler<CompleteJobCommand, CompleteJobResult>
{
    public async Task<CompleteJobResult> Handle(
        CompleteJobCommand request,
        CancellationToken cancellationToken)
    {
        var jobId = JobAssignmentId.From(request.JobAssignmentId);

        var job = await jobRepository.GetByIdAsync(jobId, cancellationToken)
            ?? throw new KeyNotFoundException($"Job {jobId} not found.");

        job.Start();
        job.Complete();

        await jobRepository.UpdateAsync(job, cancellationToken);

        foreach (var domainEvent in job.DomainEvents)
            await eventPublisher.PublishAsync(domainEvent, cancellationToken);

        job.ClearDomainEvents();

        return new CompleteJobResult(
            job.Id.Value,
            job.Status.ToString(),
            job.CompletedAt!.Value);
    }
}
