using FieldServiceScheduling.Domain.Common;
using FieldServiceScheduling.Domain.Enums;
using FieldServiceScheduling.Domain.Events;
using FieldServiceScheduling.Domain.Exceptions;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Aggregates;

public sealed class JobAssignment : AggregateRoot
{
    public JobAssignmentId Id { get; private set; }
    public string Description { get; private set; }
    public Address ServiceAddress { get; private set; }
    public TimeSlot ScheduledSlot { get; private set; }
    public JobStatus Status { get; private set; }
    public TechnicianId? AssignedTechnicianId { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core — properties initialized by the materializer
#pragma warning disable CS8618
    private JobAssignment() { }
#pragma warning restore CS8618

    private JobAssignment(
        JobAssignmentId id,
        string description,
        Address serviceAddress,
        TimeSlot scheduledSlot)
    {
        Id = id;
        Description = description;
        ServiceAddress = serviceAddress;
        ScheduledSlot = scheduledSlot;
        Status = JobStatus.Unassigned;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static JobAssignment Create(
        string description,
        Address serviceAddress,
        TimeSlot scheduledSlot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        return new JobAssignment(JobAssignmentId.New(), description, serviceAddress, scheduledSlot);
    }

    public void AssignTechnician(TechnicianId technicianId)
    {
        if (Status is not (JobStatus.Unassigned or JobStatus.Assigned))
            throw new InvalidJobStateException(Id, Status, "assign technician");

        AssignedTechnicianId = technicianId;
        Status = JobStatus.Assigned;

        RaiseDomainEvent(new TechnicianAssignedToJob(Id, technicianId, ScheduledSlot));
    }

    public void Start()
    {
        if (Status != JobStatus.Assigned)
            throw new InvalidJobStateException(Id, Status, "start");

        Status = JobStatus.InProgress;
    }

    public void Complete()
    {
        if (Status != JobStatus.InProgress)
            throw new InvalidJobStateException(Id, Status, "complete");

        Status = JobStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;

        RaiseDomainEvent(new JobCompleted(Id, AssignedTechnicianId!.Value, CompletedAt.Value));
    }

    public void Cancel()
    {
        if (Status is JobStatus.Completed or JobStatus.Cancelled)
            throw new InvalidJobStateException(Id, Status, "cancel");

        Status = JobStatus.Cancelled;
    }
}
