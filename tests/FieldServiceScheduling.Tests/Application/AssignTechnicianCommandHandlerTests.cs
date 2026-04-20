using FieldServiceScheduling.Application.Commands.AssignTechnician;
using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Exceptions;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using Moq;

namespace FieldServiceScheduling.Tests.Application;

public sealed class AssignTechnicianCommandHandlerTests
{
    private readonly Mock<IJobAssignmentRepository> _jobRepo = new();
    private readonly Mock<ITechnicianAvailabilityChecker> _availabilityChecker = new();
    private readonly Mock<ISchedulingEventPublisher> _eventPublisher = new();
    private readonly AssignTechnicianCommandHandler _sut;

    private static readonly TimeSlot Slot = new(
        DateTimeOffset.UtcNow.AddHours(1),
        DateTimeOffset.UtcNow.AddHours(3));

    public AssignTechnicianCommandHandlerTests()
    {
        _sut = new AssignTechnicianCommandHandler(
            _jobRepo.Object,
            _availabilityChecker.Object,
            _eventPublisher.Object);
    }

    [Fact]
    public async Task Handle_WhenTechnicianAvailable_AssignsAndPublishesEvent()
    {
        var job = JobAssignment.Create("Repair boiler", new Address("1 St", "City", "CA", "90001"), Slot);
        var techId = TechnicianId.New();

        _jobRepo.Setup(r => r.GetByIdAsync(job.Id, default)).ReturnsAsync(job);
        _availabilityChecker.Setup(c => c.IsAvailableAsync(techId, Slot, default)).ReturnsAsync(true);

        var result = await _sut.Handle(new AssignTechnicianCommand(job.Id.Value, techId.Value), default);

        Assert.Equal("Assigned", result.Status);
        _jobRepo.Verify(r => r.UpdateAsync(job, default), Times.Once);
        _eventPublisher.Verify(p => p.PublishAsync(It.IsAny<FieldServiceScheduling.Domain.Common.DomainEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenTechnicianNotAvailable_ThrowsTechnicianNotAvailableException()
    {
        var job = JobAssignment.Create("Fix pipe", new Address("2 Rd", "City", "CA", "90001"), Slot);
        var techId = TechnicianId.New();

        _jobRepo.Setup(r => r.GetByIdAsync(job.Id, default)).ReturnsAsync(job);
        _availabilityChecker.Setup(c => c.IsAvailableAsync(techId, Slot, default)).ReturnsAsync(false);

        await Assert.ThrowsAsync<TechnicianNotAvailableException>(() =>
            _sut.Handle(new AssignTechnicianCommand(job.Id.Value, techId.Value), default));
    }

    [Fact]
    public async Task Handle_WhenJobNotFound_ThrowsKeyNotFoundException()
    {
        var missingId = Guid.NewGuid();
        _jobRepo.Setup(r => r.GetByIdAsync(It.IsAny<JobAssignmentId>(), default))
            .ReturnsAsync((JobAssignment?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.Handle(new AssignTechnicianCommand(missingId, Guid.NewGuid()), default));
    }
}
