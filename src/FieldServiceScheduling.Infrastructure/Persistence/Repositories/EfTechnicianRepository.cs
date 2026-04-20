using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FieldServiceScheduling.Infrastructure.Persistence.Repositories;

internal sealed class EfTechnicianRepository(FieldServiceDbContext dbContext)
    : ITechnicianRepository
{
    public async Task<Technician?> GetByIdAsync(TechnicianId id, CancellationToken ct) =>
        await dbContext.Technicians.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Technician>> GetAllAsync(CancellationToken ct) =>
        await dbContext.Technicians.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Technician technician, CancellationToken ct)
    {
        await dbContext.Technicians.AddAsync(technician, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Technician technician, CancellationToken ct)
    {
        dbContext.Technicians.Update(technician);
        await dbContext.SaveChangesAsync(ct);
    }
}
