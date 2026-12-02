using Acetato.Application.Abstractions;
using Acetato.Application.Hotkeys;
using Acetato.Application.Localization;
using Acetato.Domain;
using Acetato.Presentation.ViewModels;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Tarjeta de bienvenida bajo la barra (HU-38): los atajos vigentes, cuándo sale y que se
/// esconde y vuelve con la barra.
/// </summary>
public sealed class WelcomeCardViewModelTests : IDisposable
{
    private static readonly KeyChord CtrlAltJ = new(HotkeyModifiers.Ctrl | HotkeyModifiers.Alt, HotkeyKey.J);

    private readonly HotkeyCoordinator _coordinator = TestCoordinators.Started();
    private readonly IOverlayController _controller = Substitute.For<IOverlayController>();
    private readonly LanguageSettings _language = TestLanguage.Create();
    private readonly ToolbarShortcuts _shortcuts;

    public WelcomeCardViewModelTests() => _shortcuts = new ToolbarShortcuts(_coordinator, new TextCatalog(_language));

    private WelcomeCardViewModel Create(bool barVisible, bool seen = false)
    {
        _controller.IsVisible.Returns(barVisible);
        return TestWelcome.Card(_controller, _shortcuts, seen);
    }

    private void SetBarVisible(bool visible)
    {
        _controller.IsVisible.Returns(visible);
        _controller.StateChanged += Raise.Event();
    }

    [Fact]
    public void Shows_the_three_rows_with_the_current_shortcuts()
    {
        using var card = Create(barVisible: true);

        card.Rows.Select(row => (row.Key, row.Label)).Should().Equal(
            ("Ctrl+Alt+D", "Mostrar u ocultar"),
            ("Esc", "Volver a usar la pantalla"),
            ("Ctrl+Alt+H", "Plegar la barra"));
    }

    [Fact]
    public void Changing_the_language_updates_the_open_card()
    {
        using var card = Create(barVisible: true);
        _coordinator.Remove(HotkeyAction.ToggleToolbarCollapsed);
        var changed = new List<string?>();
        card.Rows[0].PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _language.Select(LanguageChoice.English);

        card.Rows.Select(row => (row.Key, row.Label)).Should().Equal(
            ("Ctrl+Alt+D", "Show or hide"),
            ("Esc", "Use the screen again"),
            ("No shortcut", "Collapse the toolbar"));
        changed.Should().Contain(nameof(WelcomeShortcutRow.Label));
        card.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Changing_a_shortcut_in_settings_updates_the_open_card()
    {
        using var card = Create(barVisible: true);
        var collapse = card.Rows[2];
        var changed = new List<string?>();
        collapse.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _coordinator.Assign(HotkeyAction.ToggleToolbarCollapsed, CtrlAltJ);

        collapse.Key.Should().Be("Ctrl+Alt+J");
        changed.Should().Contain(nameof(WelcomeShortcutRow.Key));
        card.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void An_action_without_shortcut_says_so()
    {
        using var card = Create(barVisible: true);

        _coordinator.Remove(HotkeyAction.ToggleToolbarCollapsed);

        card.Rows[2].Key.Should().Be("Sin atajo");
    }

    [Fact]
    public void Opens_the_first_time_the_bar_is_seen()
    {
        using var card = Create(barVisible: true);

        card.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Opened_hidden_it_waits_until_the_bar_is_shown()
    {
        using var card = Create(barVisible: false);
        card.IsOpen.Should().BeFalse();

        SetBarVisible(true);

        card.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Does_not_open_once_seen()
    {
        using var card = Create(barVisible: true, seen: true);

        card.IsOpen.Should().BeFalse();
    }

    [Fact]
    public void Hides_with_the_bar_and_comes_back_with_it()
    {
        using var card = Create(barVisible: true);

        SetBarVisible(false);
        card.IsOpen.Should().BeFalse();

        SetBarVisible(true);
        card.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Leaving_drawing_mode_keeps_it_open()
    {
        using var card = Create(barVisible: true);

        // Esc pasa a modo puntero: la barra sigue visible y el controlador avisa igual.
        _controller.IsDrawingMode.Returns(false);
        _controller.StateChanged += Raise.Event();

        card.IsOpen.Should().BeTrue();
    }

    [Fact]
    public void Understood_closes_it_for_good()
    {
        using var card = Create(barVisible: true);

        card.DismissCommand.Execute(null);
        SetBarVisible(false);
        SetBarVisible(true);

        card.IsOpen.Should().BeFalse();
    }

    public void Dispose()
    {
        _shortcuts.Dispose();
        _coordinator.Dispose();
    }
}
