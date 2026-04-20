using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FieldServiceScheduling.Infrastructure.Persistence.Configurations;

internal sealed class TechnicianConfiguration : IEntityTypeConfiguration<Technician>
{
    public void Configure(EntityTypeBuilder<Technician> builder)
    {
        builder.ToTable("Technicians");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasConversion(
                id => id.Value,
                value => TechnicianId.From(value))
            .HasColumnName("Id");

        builder.Property(t => t.FullName).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Email).HasMaxLength(200).IsRequired();
        builder.HasIndex(t => t.Email).IsUnique();

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.CreatedAt).IsRequired();

        // Store skills as a comma-separated string in a single column
        builder.Property(t => t.Skills)
            .HasConversion(
                skills => string.Join(',', skills),
                raw => raw.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList().AsReadOnly())
            .HasColumnName("Skills")
            .HasMaxLength(2000);

        builder.Ignore(t => t.DomainEvents);
    }
}
