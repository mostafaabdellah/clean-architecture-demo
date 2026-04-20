namespace FieldServiceScheduling.Domain.ValueObjects;

public sealed record TimeSlot
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }

    public TimeSlot(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
            throw new ArgumentException("End must be after start.", nameof(end));

        Start = start;
        End = end;
    }

    public TimeSpan Duration => End - Start;

    public bool Overlaps(TimeSlot other) =>
        Start < other.End && End > other.Start;

    public override string ToString() => $"{Start:o} – {End:o}";
}
