using FieldServiceScheduling.Domain.Common;
using FieldServiceScheduling.Domain.Enums;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Aggregates;

public sealed class Technician : AggregateRoot
{
    public TechnicianId Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public IReadOnlyList<string> Skills { get; private set; }
    public TechnicianStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core — properties initialized by the materializer
#pragma warning disable CS8618
    private Technician() { }
#pragma warning restore CS8618

    private Technician(
        TechnicianId id,
        string fullName,
        string email,
        IEnumerable<string> skills)
    {
        Id = id;
        FullName = fullName;
        Email = email;
        Skills = skills.ToList().AsReadOnly();
        Status = TechnicianStatus.Available;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Technician Create(string fullName, string email, IEnumerable<string> skills)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return new Technician(TechnicianId.New(), fullName, email, skills);
    }

    public void SetStatus(TechnicianStatus status) => Status = status;

    public bool IsAvailable => Status == TechnicianStatus.Available;
}
