using FieldServiceScheduling.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace FieldServiceScheduling.Infrastructure.Persistence;

public sealed class FieldServiceDbContext(DbContextOptions<FieldServiceDbContext> options)
    : DbContext(options)
{
    public DbSet<JobAssignment> JobAssignments => Set<JobAssignment>();
    public DbSet<Technician> Technicians => Set<Technician>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FieldServiceDbContext).Assembly);
    }
}
