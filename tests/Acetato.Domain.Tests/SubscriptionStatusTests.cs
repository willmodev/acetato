using Acetato.Domain;
using FluentAssertions;
using Xunit;

namespace Acetato.Domain.Tests;

public sealed class SubscriptionStatusTests
{
    [Fact]
    public void IsUnlocked_is_false_without_subscription()
    {
        SubscriptionStatus.None.IsUnlocked.Should().BeFalse();
    }

    [Fact]
    public void IsUnlocked_is_true_on_trial_and_when_active()
    {
        SubscriptionStatus.Trial(new DateOnly(2026, 12, 15)).IsUnlocked.Should().BeTrue();
        SubscriptionStatus.Active.IsUnlocked.Should().BeTrue();
    }

    [Fact]
    public void Trial_keeps_its_end_date()
    {
        SubscriptionStatus.Trial(new DateOnly(2026, 12, 15)).TrialEndsOn.Should().Be(new DateOnly(2026, 12, 15));
    }
}
