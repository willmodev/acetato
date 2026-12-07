using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Domain;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Acetato.Application.Tests;

/// <summary>El portero de la suscripción (HU-40): respuesta, nota guardada y bloqueo.</summary>
public sealed class SubscriptionGateTests
{
    private static readonly DateOnly TrialEnd = new(2026, 11, 10);

    private readonly ISubscriptionSource _source = Substitute.For<ISubscriptionSource>();
    private readonly InMemorySubscriptionCache _cache = new();
    private readonly ManualTimeProvider _time = new();

    private SubscriptionGate Create() =>
        new(_source, _cache, _time, NullLogger<SubscriptionGate>.Instance);

    private void SourceAnswers(SubscriptionStatus? status) =>
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(status);

    private void NoteFromDaysAgo(SubscriptionStatus status, int days) =>
        _cache.Entry = new CachedSubscription(status, _time.GetLocalNow().AddDays(-days));

    [Fact]
    public void Starts_locked()
    {
        var gate = Create();

        gate.IsUnlocked.Should().BeFalse();
        gate.Status.Should().Be(SubscriptionStatus.None);
    }

    [Fact]
    public async Task RefreshAsync_with_an_answer_saves_it_with_the_current_time()
    {
        SourceAnswers(SubscriptionStatus.Trial(TrialEnd));
        var gate = Create();

        var answered = await gate.RefreshAsync();

        answered.Should().BeTrue();
        gate.IsUnlocked.Should().BeTrue();
        _cache.Entry.Should().Be(new CachedSubscription(SubscriptionStatus.Trial(TrialEnd), _time.GetLocalNow()));
    }

    [Fact]
    public async Task RefreshAsync_with_an_answer_of_none_locks_and_saves_it()
    {
        NoteFromDaysAgo(SubscriptionStatus.Active, days: 1);
        SourceAnswers(SubscriptionStatus.None);
        var gate = Create();

        await gate.RefreshAsync();

        gate.IsUnlocked.Should().BeFalse();
        _cache.Entry!.Status.Should().Be(SubscriptionStatus.None);
    }

    [Fact]
    public async Task RefreshAsync_without_an_answer_uses_a_valid_note()
    {
        NoteFromDaysAgo(SubscriptionStatus.Active, days: 6);
        SourceAnswers(null);
        var gate = Create();

        var answered = await gate.RefreshAsync();

        answered.Should().BeFalse();
        gate.Status.Should().Be(SubscriptionStatus.Active);
    }

    [Fact]
    public async Task RefreshAsync_without_an_answer_and_an_old_note_stays_locked()
    {
        NoteFromDaysAgo(SubscriptionStatus.Active, days: 8);
        SourceAnswers(null);
        var gate = Create();

        await gate.RefreshAsync();

        gate.IsUnlocked.Should().BeFalse();
    }

    [Fact]
    public async Task RefreshAsync_without_an_answer_and_no_note_stays_locked()
    {
        SourceAnswers(null);
        var gate = Create();

        await gate.RefreshAsync();

        gate.IsUnlocked.Should().BeFalse();
    }

    [Fact]
    public async Task RefreshAsync_without_an_answer_and_a_note_from_the_future_stays_locked()
    {
        NoteFromDaysAgo(SubscriptionStatus.Active, days: -2);
        SourceAnswers(null);
        var gate = Create();

        await gate.RefreshAsync();

        gate.IsUnlocked.Should().BeFalse();
    }

    [Fact]
    public async Task RefreshAsync_locks_an_open_gate_when_the_note_expires()
    {
        SourceAnswers(SubscriptionStatus.Active);
        var gate = Create();
        await gate.RefreshAsync();

        SourceAnswers(null);
        _time.Advance(TimeSpan.FromDays(8));
        await gate.RefreshAsync();

        gate.IsUnlocked.Should().BeFalse();
    }

    [Fact]
    public async Task StartTrialAsync_saves_the_trial_and_raises_Changed()
    {
        _source.StartTrialAsync(Arg.Any<CancellationToken>()).Returns(SubscriptionStatus.Trial(TrialEnd));
        var gate = Create();
        var changes = 0;
        gate.Changed += (_, _) => changes++;

        var answered = await gate.StartTrialAsync();

        answered.Should().BeTrue();
        changes.Should().Be(1);
        gate.Status.Should().Be(SubscriptionStatus.Trial(TrialEnd));
        _cache.Entry!.Status.Should().Be(SubscriptionStatus.Trial(TrialEnd));
    }

    [Fact]
    public async Task StartTrialAsync_without_an_answer_changes_nothing()
    {
        _source.StartTrialAsync(Arg.Any<CancellationToken>()).Returns((SubscriptionStatus?)null);
        var gate = Create();
        var changes = 0;
        gate.Changed += (_, _) => changes++;

        var answered = await gate.StartTrialAsync();

        answered.Should().BeFalse();
        changes.Should().Be(0);
        _cache.Entry.Should().BeNull();
    }

    [Fact]
    public async Task Changed_is_not_raised_when_the_answer_repeats()
    {
        SourceAnswers(SubscriptionStatus.Active);
        var gate = Create();
        await gate.RefreshAsync();
        var changes = 0;
        gate.Changed += (_, _) => changes++;

        await gate.RefreshAsync();

        changes.Should().Be(0);
    }
}
