namespace FieldServiceScheduling.Domain.ValueObjects;

public readonly record struct JobAssignmentId(Guid Value)
{
    public static JobAssignmentId New() => new(Guid.NewGuid());
    public static JobAssignmentId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
