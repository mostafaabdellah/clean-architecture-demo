using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Tests.Domain;

public sealed class TimeSlotTests
{
    private static readonly DateTimeOffset Base = DateTimeOffset.UtcNow;

    [Fact]
    public void Constructor_EndBeforeStart_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new TimeSlot(Base.AddHours(2), Base.AddHours(1)));
    }

    [Fact]
    public void Constructor_EqualStartAndEnd_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new TimeSlot(Base, Base));
    }

    [Theory]
    [InlineData(0, 4, 1, 3, true)]   // fully contained
    [InlineData(0, 2, 1, 3, true)]   // partially overlapping
    [InlineData(0, 2, 2, 4, false)]  // adjacent (not overlapping)
    [InlineData(0, 2, 3, 5, false)]  // disjoint
    public void Overlaps_VariousScenarios(
        int aStart, int aEnd, int bStart, int bEnd, bool expected)
    {
        var a = new TimeSlot(Base.AddHours(aStart), Base.AddHours(aEnd));
        var b = new TimeSlot(Base.AddHours(bStart), Base.AddHours(bEnd));

        Assert.Equal(expected, a.Overlaps(b));
    }

    [Fact]
    public void Duration_ReturnsCorrectSpan()
    {
        var slot = new TimeSlot(Base, Base.AddHours(2));
        Assert.Equal(TimeSpan.FromHours(2), slot.Duration);
    }
}
