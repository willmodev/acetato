#if DEBUG
using Acetato.Domain;
using Acetato.Infrastructure.Subscription;
using FluentAssertions;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>El interruptor de desarrollo que hace de tienda (HU-40).</summary>
public sealed class DevSubscriptionSourceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 9, 0, 0, TimeSpan.FromHours(-5));
    private static readonly DateOnly InSevenDays = new(2026, 12, 15);

    private static Task<SubscriptionStatus?> AnswerFor(params string[] args) =>
        new DevSubscriptionSource(args, new FixedTimeProvider(Now)).GetStatusAsync(CancellationToken.None);

    [Fact]
    public async Task Without_the_argument_answers_none()
    {
        (await AnswerFor()).Should().Be(SubscriptionStatus.None);
    }

    [Fact]
    public async Task Understands_prueba_with_seven_days()
    {
        (await AnswerFor("--suscripcion=prueba")).Should().Be(SubscriptionStatus.Trial(InSevenDays));
    }

    [Fact]
    public async Task Understands_activa()
    {
        (await AnswerFor("--suscripcion=activa")).Should().Be(SubscriptionStatus.Active);
    }

    [Fact]
    public async Task Understands_ninguna()
    {
        (await AnswerFor("--suscripcion=ninguna")).Should().Be(SubscriptionStatus.None);
    }

    [Fact]
    public async Task Ignores_case_and_other_arguments()
    {
        (await AnswerFor("--background", "--SUSCRIPCION=Activa")).Should().Be(SubscriptionStatus.Active);
    }

    [Fact]
    public async Task An_unknown_value_answers_none()
    {
        (await AnswerFor("--suscripcion=gratis")).Should().Be(SubscriptionStatus.None);
    }

    [Fact]
    public async Task StartTrialAsync_turns_none_into_a_seven_day_trial()
    {
        var source = new DevSubscriptionSource([], new FixedTimeProvider(Now));

        var started = await source.StartTrialAsync(CancellationToken.None);

        started.Should().Be(SubscriptionStatus.Trial(InSevenDays));
        (await source.GetStatusAsync(CancellationToken.None)).Should().Be(SubscriptionStatus.Trial(InSevenDays));
    }

    [Fact]
    public async Task StartTrialAsync_keeps_an_active_subscription()
    {
        var source = new DevSubscriptionSource(["--suscripcion=activa"], new FixedTimeProvider(Now));

        (await source.StartTrialAsync(CancellationToken.None)).Should().Be(SubscriptionStatus.Active);
    }
}
#endif
