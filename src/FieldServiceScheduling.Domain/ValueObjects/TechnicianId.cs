namespace FieldServiceScheduling.Domain.ValueObjects;

public readonly record struct TechnicianId(Guid Value)
{
    public static TechnicianId New() => new(Guid.NewGuid());
    public static TechnicianId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
