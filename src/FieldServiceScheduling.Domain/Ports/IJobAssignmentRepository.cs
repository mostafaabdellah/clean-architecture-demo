using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Ports;

public interface IJobAssignmentRepository
{
    Task<JobAssignment?> GetByIdAsync(JobAssignmentId id, CancellationToken ct = default);
    Task<IReadOnlyList<JobAssignment>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(JobAssignment job, CancellationToken ct = default);
    Task UpdateAsync(JobAssignment job, CancellationToken ct = default);
}
