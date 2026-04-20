using System.Collections.Concurrent;
using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Infrastructure.Adapters.InMemory;

public sealed class InMemoryJobAssignmentRepository : IJobAssignmentRepository
{
    private readonly ConcurrentDictionary<Guid, JobAssignment> _store = new();

    public Task<JobAssignment?> GetByIdAsync(JobAssignmentId id, CancellationToken ct) =>
        Task.FromResult(_store.TryGetValue(id.Value, out var job) ? job : null);

    public Task<IReadOnlyList<JobAssignment>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<JobAssignment>>(_store.Values.ToList().AsReadOnly());

    public Task AddAsync(JobAssignment job, CancellationToken ct)
    {
        _store[job.Id.Value] = job;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(JobAssignment job, CancellationToken ct)
    {
        _store[job.Id.Value] = job;
        return Task.CompletedTask;
    }
}
