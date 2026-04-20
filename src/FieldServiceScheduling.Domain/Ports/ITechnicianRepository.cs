using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Ports;

public interface ITechnicianRepository
{
    Task<Technician?> GetByIdAsync(TechnicianId id, CancellationToken ct = default);
    Task<IReadOnlyList<Technician>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Technician technician, CancellationToken ct = default);
    Task UpdateAsync(Technician technician, CancellationToken ct = default);
}
