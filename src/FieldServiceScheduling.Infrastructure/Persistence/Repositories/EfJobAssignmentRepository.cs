using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FieldServiceScheduling.Infrastructure.Persistence.Repositories;

internal sealed class EfJobAssignmentRepository(FieldServiceDbContext dbContext)
    : IJobAssignmentRepository
{
    public async Task<JobAssignment?> GetByIdAsync(JobAssignmentId id, CancellationToken ct) =>
        await dbContext.JobAssignments.FirstOrDefaultAsync(j => j.Id == id, ct);

    public async Task<IReadOnlyList<JobAssignment>> GetAllAsync(CancellationToken ct) =>
        await dbContext.JobAssignments.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(JobAssignment job, CancellationToken ct)
    {
        await dbContext.JobAssignments.AddAsync(job, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(JobAssignment job, CancellationToken ct)
    {
        dbContext.JobAssignments.Update(job);
        await dbContext.SaveChangesAsync(ct);
    }
}
