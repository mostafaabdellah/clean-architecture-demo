using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Enums;
using FieldServiceScheduling.Domain.Events;
using FieldServiceScheduling.Domain.Exceptions;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Tests.Domain;

public sealed class JobAssignmentTests
{
    private static JobAssignment CreateJob() => JobAssignment.Create(
        "Fix HVAC unit",
        new Address("123 Main St", "Los Angeles", "CA", "90001"),
        new TimeSlot(
            DateTimeOffset.UtcNow.AddHours(1),
            DateTimeOffset.UtcNow.AddHours(3)));

    [Fact]
    public void Create_SetsStatusToUnassigned()
    {
        var job = CreateJob();
        Assert.Equal(JobStatus.Unassigned, job.Status);
    }

    [Fact]
    public void AssignTechnician_TransitionsToAssignedAndRaisesEvent()
    {
        var job = CreateJob();
        var techId = TechnicianId.New();

        job.AssignTechnician(techId);

        Assert.Equal(JobStatus.Assigned, job.Status);
        Assert.Equal(techId, job.AssignedTechnicianId);
        var evt = Assert.Single(job.DomainEvents);
        Assert.IsType<TechnicianAssignedToJob>(evt);
    }

    [Fact]
    public void AssignTechnician_WhenAlreadyAssigned_ReassignsSuccessfully()
    {
        var job = CreateJob();
        var firstTech = TechnicianId.New();
        var secondTech = TechnicianId.New();

        job.AssignTechnician(firstTech);
        job.AssignTechnician(secondTech);

        Assert.Equal(secondTech, job.AssignedTechnicianId);
    }

    [Fact]
    public void Complete_AfterStartTransitionsToCompleted_AndRaisesEvent()
    {
        var job = CreateJob();
        job.AssignTechnician(TechnicianId.New());
        job.Start();
        job.Complete();

        Assert.Equal(JobStatus.Completed, job.Status);
        Assert.NotNull(job.CompletedAt);
        Assert.Contains(job.DomainEvents, e => e is JobCompleted);
    }

    [Fact]
    public void Complete_WithoutStart_ThrowsInvalidJobStateException()
    {
        var job = CreateJob();
        job.AssignTechnician(TechnicianId.New());

        Assert.Throws<InvalidJobStateException>(() => job.Complete());
    }

    [Fact]
    public void Cancel_WhenCompleted_ThrowsInvalidJobStateException()
    {
        var job = CreateJob();
        job.AssignTechnician(TechnicianId.New());
        job.Start();
        job.Complete();

        Assert.Throws<InvalidJobStateException>(() => job.Cancel());
    }

    [Fact]
    public void ClearDomainEvents_EmptiesEvents()
    {
        var job = CreateJob();
        job.AssignTechnician(TechnicianId.New());

        job.ClearDomainEvents();

        Assert.Empty(job.DomainEvents);
    }
}
