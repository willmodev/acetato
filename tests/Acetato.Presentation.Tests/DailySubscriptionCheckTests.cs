using Acetato.Application.Abstractions;
using Acetato.Application.Startup;
using Acetato.Application.Subscription;
using Acetato.Domain;
using Acetato.Presentation.Subscription;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>La pregunta diaria por la suscripción (HU-40).</summary>
public sealed class DailySubscriptionCheckTests : IDisposable
{
    private readonly ISubscriptionSource _source = Substitute.For<ISubscriptionSource>();
    private readonly ManualTimerProvider _time = new();
    private readonly InlineSynchronizationContext _context = new();
    private readonly SubscriptionGate _gate;
    private readonly DailySubscriptionCheck _check;

    public DailySubscriptionCheckTests()
    {
        _gate = new SubscriptionGate(_source, Substitute.For<ISubscriptionCache>(), _time, NullLogger<SubscriptionGate>.Instance);
        _check = new DailySubscriptionCheck(_gate, _time);
    }

    [Fact]
    public void Starts_a_timer_every_twenty_four_hours()
    {
        _check.Start(_context);

        _time.Timers.Should().ContainSingle();
        _time.Timers[0].DueTime.Should().Be(TimeSpan.FromHours(24));
        _time.Timers[0].Period.Should().Be(TimeSpan.FromHours(24));
    }

    [Fact]
    public void Starting_twice_keeps_a_single_timer()
    {
        _check.Start(_context);
        _check.Start(_context);

        _time.Timers.Should().ContainSingle();
    }

    [Fact]
    public async Task Each_tick_asks_again_on_the_interface_thread()
    {
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(SubscriptionStatus.Active);
        _check.Start(_context);

        _time.Timers[0].Fire();

        await _source.Received(1).GetStatusAsync(Arg.Any<CancellationToken>());
        _context.Posts.Should().Be(1);
        _gate.IsUnlocked.Should().BeTrue();
    }

    [Fact]
    public async Task When_the_subscription_ends_the_tick_hides_the_layer_and_the_bar()
    {
        var overlay = Substitute.For<IOverlayController>();
        overlay.When(o => o.Toggle()).Do(_ => overlay.IsVisible.Returns(!overlay.IsVisible));
        var access = new SubscriptionLock(_gate, overlay, Substitute.For<ISubscriptionPrompt>());
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(SubscriptionStatus.Active);
        await access.StartAsync(LaunchMode.Normal);
        _check.Start(_context);
        overlay.IsVisible.Should().BeTrue();

        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(SubscriptionStatus.None);
        _time.Timers[0].Fire();

        overlay.IsVisible.Should().BeFalse();
    }

    [Fact]
    public void Dispose_stops_the_timer()
    {
        _check.Start(_context);

        _check.Dispose();

        _time.Timers[0].IsDisposed.Should().BeTrue();
    }

    public void Dispose() => _check.Dispose();
}
