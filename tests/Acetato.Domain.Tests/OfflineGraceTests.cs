using Acetato.Domain;
using FluentAssertions;
using Xunit;

namespace Acetato.Domain.Tests;

public sealed class OfflineGraceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 10, 0, 0, TimeSpan.FromHours(-5));

    [Fact]
    public void IsUsable_accepts_a_note_six_days_old()
    {
        OfflineGrace.IsUsable(Now.AddDays(-6), Now).Should().BeTrue();
    }

    [Fact]
    public void IsUsable_rejects_a_note_eight_days_old()
    {
        OfflineGrace.IsUsable(Now.AddDays(-8), Now).Should().BeFalse();
    }

    [Fact]
    public void IsUsable_accepts_a_note_exactly_seven_days_old()
    {
        OfflineGrace.IsUsable(Now - OfflineGrace.Limit, Now).Should().BeTrue();
    }

    [Fact]
    public void IsUsable_accepts_a_note_written_right_now()
    {
        OfflineGrace.IsUsable(Now, Now).Should().BeTrue();
    }

    [Fact]
    public void IsUsable_rejects_a_note_dated_in_the_future_when_the_clock_was_turned_back()
    {
        OfflineGrace.IsUsable(confirmedAt: Now, now: Now.AddDays(-2)).Should().BeFalse();
    }

    [Fact]
    public void IsUsable_compares_instants_not_local_dates()
    {
        // Misma hora real escrita con otra zona horaria: la nota tiene 0 de antigüedad.
        var sameInstantUtc = Now.ToUniversalTime();

        OfflineGrace.IsUsable(sameInstantUtc, Now).Should().BeTrue();
    }
}
