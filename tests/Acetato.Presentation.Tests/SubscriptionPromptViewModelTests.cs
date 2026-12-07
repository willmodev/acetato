using Acetato.Application.Abstractions;
using Acetato.Application.Subscription;
using Acetato.Domain;
using Acetato.Presentation.ViewModels;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>La ventanita de suscripción (HU-40): sus dos botones y el mensaje sin respuesta.</summary>
public sealed class SubscriptionPromptViewModelTests
{
    private static readonly SubscriptionStatus Trial = SubscriptionStatus.Trial(new DateOnly(2026, 12, 15));

    private readonly ISubscriptionSource _source = Substitute.For<ISubscriptionSource>();
    private readonly SubscriptionGate _gate;
    private readonly SubscriptionPromptViewModel _viewModel;
    private int _closeRequests;

    public SubscriptionPromptViewModelTests()
    {
        _gate = new SubscriptionGate(_source, Substitute.For<ISubscriptionCache>(), TimeProvider.System, NullLogger<SubscriptionGate>.Instance);
        _viewModel = new SubscriptionPromptViewModel(_gate, Substitute.For<IWindowDragHandler>());
        _viewModel.CloseRequested += (_, _) => _closeRequests++;
    }

    [Fact]
    public async Task StartTrial_asks_the_gate_and_closes_when_unlocked()
    {
        _source.StartTrialAsync(Arg.Any<CancellationToken>()).Returns(Trial);

        await _viewModel.StartTrialCommand.ExecuteAsync(null);

        await _source.Received(1).StartTrialAsync(Arg.Any<CancellationToken>());
        _gate.IsUnlocked.Should().BeTrue();
        _closeRequests.Should().Be(1);
        _viewModel.ShowConnectionError.Should().BeFalse();
    }

    [Fact]
    public async Task StartTrial_without_answer_shows_the_connection_message_and_stays_open()
    {
        _source.StartTrialAsync(Arg.Any<CancellationToken>()).Returns((SubscriptionStatus?)null);

        await _viewModel.StartTrialCommand.ExecuteAsync(null);

        _viewModel.ShowConnectionError.Should().BeTrue();
        _closeRequests.Should().Be(0);
    }

    [Fact]
    public async Task StartTrial_answered_without_subscription_stays_open_without_message()
    {
        _source.StartTrialAsync(Arg.Any<CancellationToken>()).Returns(SubscriptionStatus.None);

        await _viewModel.StartTrialCommand.ExecuteAsync(null);

        _viewModel.ShowConnectionError.Should().BeFalse();
        _closeRequests.Should().Be(0);
    }

    [Theory]
    [MemberData(nameof(UnlockedAnswers))]
    public async Task CheckSubscription_closes_when_active_or_on_trial(SubscriptionStatus answer)
    {
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(answer);

        await _viewModel.CheckSubscriptionCommand.ExecuteAsync(null);

        _closeRequests.Should().Be(1);
    }

    [Fact]
    public async Task CheckSubscription_without_answer_shows_the_connection_message()
    {
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns((SubscriptionStatus?)null);

        await _viewModel.CheckSubscriptionCommand.ExecuteAsync(null);

        _viewModel.ShowConnectionError.Should().BeTrue();
        _closeRequests.Should().Be(0);
    }

    [Fact]
    public async Task Buttons_are_disabled_while_asking()
    {
        var pending = new TaskCompletionSource<SubscriptionStatus?>();
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(pending.Task);

        var asking = _viewModel.CheckSubscriptionCommand.ExecuteAsync(null);

        _viewModel.StartTrialCommand.CanExecute(null).Should().BeFalse();
        _viewModel.CheckSubscriptionCommand.CanExecute(null).Should().BeFalse();
        pending.SetResult(SubscriptionStatus.Active);
        await asking.ConfigureAwait(true);
        _viewModel.StartTrialCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public void Close_requests_closing()
    {
        _viewModel.CloseCommand.Execute(null);

        _closeRequests.Should().Be(1);
    }

    public static TheoryData<SubscriptionStatus> UnlockedAnswers() => new() { SubscriptionStatus.Active, Trial };
}
