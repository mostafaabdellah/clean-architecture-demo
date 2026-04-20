using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Enums;
using FieldServiceScheduling.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldServiceScheduling.Infrastructure.Persistence.Configurations;

internal sealed class JobAssignmentConfiguration : IEntityTypeConfiguration<JobAssignment>
{
    public void Configure(EntityTypeBuilder<JobAssignment> builder)
    {
        builder.ToTable("JobAssignments");

        builder.HasKey(j => j.Id);

        builder.Property(j => j.Id)
            .HasConversion(
                id => id.Value,
                value => JobAssignmentId.From(value))
            .HasColumnName("Id");

        builder.Property(j => j.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(j => j.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(j => j.AssignedTechnicianId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? TechnicianId.From(value.Value) : null)
            .HasColumnName("AssignedTechnicianId");

        builder.Property(j => j.CompletedAt);
        builder.Property(j => j.CreatedAt).IsRequired();

        builder.OwnsOne(j => j.ServiceAddress, addr =>
        {
            addr.Property(a => a.Street).HasMaxLength(200).HasColumnName("Street").IsRequired();
            addr.Property(a => a.City).HasMaxLength(100).HasColumnName("City").IsRequired();
            addr.Property(a => a.State).HasMaxLength(50).HasColumnName("State").IsRequired();
            addr.Property(a => a.PostalCode).HasMaxLength(20).HasColumnName("PostalCode").IsRequired();
            addr.Property(a => a.Country).HasMaxLength(50).HasColumnName("Country").IsRequired();
        });

        builder.OwnsOne(j => j.ScheduledSlot, slot =>
        {
            slot.Property(s => s.Start).HasColumnName("SlotStart").IsRequired();
            slot.Property(s => s.End).HasColumnName("SlotEnd").IsRequired();
        });

        builder.Ignore(j => j.DomainEvents);
    }
}
