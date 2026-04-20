using System.Collections.Concurrent;
using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Infrastructure.Adapters.InMemory;

public sealed class InMemoryTechnicianRepository : ITechnicianRepository
{
    private readonly ConcurrentDictionary<Guid, Technician> _store = new();

    public Task<Technician?> GetByIdAsync(TechnicianId id, CancellationToken ct) =>
        Task.FromResult(_store.TryGetValue(id.Value, out var tech) ? tech : null);

    public Task<IReadOnlyList<Technician>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Technician>>(_store.Values.ToList().AsReadOnly());

    public Task AddAsync(Technician technician, CancellationToken ct)
    {
        _store[technician.Id.Value] = technician;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Technician technician, CancellationToken ct)
    {
        _store[technician.Id.Value] = technician;
        return Task.CompletedTask;
    }
}
