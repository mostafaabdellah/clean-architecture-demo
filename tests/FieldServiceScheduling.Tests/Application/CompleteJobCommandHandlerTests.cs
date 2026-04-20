using FieldServiceScheduling.Application.Commands.CompleteJob;
using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Enums;
using FieldServiceScheduling.Domain.Exceptions;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using Moq;

namespace FieldServiceScheduling.Tests.Application;

public sealed class CompleteJobCommandHandlerTests
{
    private readonly Mock<IJobAssignmentRepository> _jobRepo = new();
    private readonly Mock<ISchedulingEventPublisher> _eventPublisher = new();
    private readonly CompleteJobCommandHandler _sut;

    private static readonly TimeSlot Slot = new(
        DateTimeOffset.UtcNow.AddHours(1),
        DateTimeOffset.UtcNow.AddHours(3));

    public CompleteJobCommandHandlerTests()
    {
        _sut = new CompleteJobCommandHandler(_jobRepo.Object, _eventPublisher.Object);
    }

    private static JobAssignment AssignedJob()
    {
        var job = JobAssignment.Create("Electrical work", new Address("5 Ave", "City", "CA", "90001"), Slot);
        job.AssignTechnician(TechnicianId.New());
        job.ClearDomainEvents();
        return job;
    }

    [Fact]
    public async Task Handle_AssignedJob_CompletesAndPublishesEvent()
    {
        var job = AssignedJob();
        _jobRepo.Setup(r => r.GetByIdAsync(job.Id, default)).ReturnsAsync(job);

        var result = await _sut.Handle(new CompleteJobCommand(job.Id.Value), default);

        Assert.Equal("Completed", result.Status);
        _eventPublisher.Verify(p => p.PublishAsync(It.IsAny<FieldServiceScheduling.Domain.Common.DomainEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task Handle_CompletedJob_ThrowsInvalidJobStateException()
    {
        var job = AssignedJob();
        job.Start();
        job.Complete();
        job.ClearDomainEvents();

        _jobRepo.Setup(r => r.GetByIdAsync(job.Id, default)).ReturnsAsync(job);

        await Assert.ThrowsAsync<InvalidJobStateException>(() =>
            _sut.Handle(new CompleteJobCommand(job.Id.Value), default));
    }
}
