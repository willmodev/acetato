using Acetato.Application.Abstractions;
using Acetato.Application.Startup;
using Acetato.Application.Subscription;
using Acetato.Domain;
using Acetato.Presentation.Subscription;
using Acetato.Presentation.ViewModels;
using Acetato.Presentation.Settings;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// El bloqueo sin suscripción (HU-40): qué se muestra al arrancar, qué pasa al desbloquear
/// o al vencer, y el menú del ícono. La ventanita y la capa son de mentira.
/// </summary>
public sealed class SubscriptionLockTests
{
    private readonly ISubscriptionSource _source = Substitute.For<ISubscriptionSource>();
    private readonly IOverlayController _overlay = Substitute.For<IOverlayController>();
    private readonly ISubscriptionPrompt _prompt = Substitute.For<ISubscriptionPrompt>();
    private readonly SubscriptionGate _gate;
    private readonly SubscriptionLock _lock;

    public SubscriptionLockTests()
    {
        _gate = new SubscriptionGate(_source, Substitute.For<ISubscriptionCache>(), TimeProvider.System, NullLogger<SubscriptionGate>.Instance);
        _lock = new SubscriptionLock(_gate, _overlay, _prompt);
        // La capa de mentira cambia de estado al mostrarla u ocultarla.
        _overlay.When(overlay => overlay.Toggle()).Do(_ => _overlay.IsVisible.Returns(!_overlay.IsVisible));
    }

    private void SourceAnswers(SubscriptionStatus? status) =>
        _source.GetStatusAsync(Arg.Any<CancellationToken>()).Returns(status);

    [Fact]
    public async Task Opened_by_hand_with_subscription_shows_the_layer_without_the_window()
    {
        SourceAnswers(SubscriptionStatus.Active);

        await _lock.StartAsync(LaunchMode.Normal);

        _overlay.IsVisible.Should().BeTrue();
        _prompt.DidNotReceive().Open();
    }

    [Fact]
    public async Task Opened_by_hand_without_subscription_shows_the_window_and_not_the_layer()
    {
        SourceAnswers(SubscriptionStatus.None);

        await _lock.StartAsync(LaunchMode.Normal);

        _prompt.Received(1).Open();
        _overlay.DidNotReceive().Toggle();
    }

    [Fact]
    public async Task Started_with_Windows_without_subscription_shows_nothing()
    {
        SourceAnswers(SubscriptionStatus.None);

        await _lock.StartAsync(LaunchMode.Background);

        _prompt.DidNotReceive().Open();
        _overlay.DidNotReceive().Toggle();
    }

    [Fact]
    public async Task Started_with_Windows_with_subscription_shows_nothing()
    {
        SourceAnswers(SubscriptionStatus.Trial(new DateOnly(2026, 12, 15)));

        await _lock.StartAsync(LaunchMode.Background);

        _overlay.DidNotReceive().Toggle();
    }

    [Fact]
    public async Task Unlocking_from_the_window_closes_it_and_shows_the_layer()
    {
        SourceAnswers(SubscriptionStatus.None);
        await _lock.StartAsync(LaunchMode.Normal);
        _prompt.IsOpen.Returns(true);

        SourceAnswers(SubscriptionStatus.Active);
        await _gate.RefreshAsync();

        _prompt.Received(1).Close();
        _overlay.IsVisible.Should().BeTrue();
    }

    [Fact]
    public async Task Unlocking_by_itself_does_not_show_the_layer()
    {
        SourceAnswers(SubscriptionStatus.None);
        await _lock.StartAsync(LaunchMode.Background);
        _prompt.IsOpen.Returns(false);

        SourceAnswers(SubscriptionStatus.Active);
        await _gate.RefreshAsync();

        _overlay.DidNotReceive().Toggle();
        _lock.IsUnlocked.Should().BeTrue();
    }

    [Fact]
    public async Task Locking_while_open_hides_the_layer_and_the_bar()
    {
        SourceAnswers(SubscriptionStatus.Active);
        await _lock.StartAsync(LaunchMode.Normal);

        SourceAnswers(SubscriptionStatus.None);
        await _gate.RefreshAsync();

        _overlay.IsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task Run_without_subscription_opens_the_window_instead()
    {
        SourceAnswers(SubscriptionStatus.None);
        await _lock.StartAsync(LaunchMode.Background);
        var ran = false;

        _lock.Run(() => ran = true);

        ran.Should().BeFalse();
        _prompt.Received(1).Open();
    }

    [Fact]
    public async Task Run_with_subscription_does_the_action()
    {
        SourceAnswers(SubscriptionStatus.Active);
        await _lock.StartAsync(LaunchMode.Background);
        var ran = false;

        _lock.Run(() => ran = true);

        ran.Should().BeTrue();
    }

    [Fact]
    public async Task The_tray_menu_follows_the_lock()
    {
        SourceAnswers(SubscriptionStatus.None);
        await _lock.StartAsync(LaunchMode.Background);
        using var tray = new TrayViewModel(_overlay, new SettingsWindowLauncher(_overlay, null!), _lock);
        var changed = new List<string?>();
        tray.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        tray.IsLocked.Should().BeTrue();
        tray.IsUnlocked.Should().BeFalse();

        SourceAnswers(SubscriptionStatus.Active);
        await _gate.RefreshAsync();

        tray.IsLocked.Should().BeFalse();
        changed.Should().Contain([nameof(TrayViewModel.IsUnlocked), nameof(TrayViewModel.IsLocked)]);
    }

    [Fact]
    public async Task Start_drawing_from_the_tray_without_subscription_opens_the_window()
    {
        SourceAnswers(SubscriptionStatus.None);
        await _lock.StartAsync(LaunchMode.Background);
        using var tray = new TrayViewModel(_overlay, new SettingsWindowLauncher(_overlay, null!), _lock);

        tray.ActivateDrawingCommand.Execute(null);

        _prompt.Received(1).Open();
        _overlay.DidNotReceive().Toggle();
    }
}
