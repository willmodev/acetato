using Acetato.Application.Abstractions;
using Acetato.Application.Drawing;
using Acetato.Application.Hotkeys;
using Acetato.Application.Localization;
using Acetato.Presentation.Settings;
using Acetato.Presentation.ViewModels;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>Ajustes en dos idiomas (HU-39): los textos armados en código cambian sin cerrar la ventana.</summary>
public sealed class SettingsTextsTests : IDisposable
{
    private readonly HotkeyCoordinator _coordinator = TestCoordinators.Started();
    private readonly LanguageSettings _language = TestLanguage.Create(LanguageChoice.Spanish);
    private readonly SettingsViewModel _settings;

    public SettingsTextsTests() =>
        _settings = new SettingsViewModel(
            _coordinator,
            Substitute.For<IWindowDragHandler>(),
            new SettingsDrawingServices(new DrawingSettings(), Substitute.For<IDrawingPreferencesStore>()),
            TestGeneral.Services(_language),
            TestAbout.Services());

    [Fact]
    public void Rows_hints_and_report_status_change_with_the_language()
    {
        var undo = _settings.DrawingRows.Single(row => row.Action == HotkeyAction.Undo);
        var changed = new List<string?>();
        undo.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _language.Select(LanguageChoice.English);

        undo.Label.Should().Be("Undo");
        changed.Should().Contain(nameof(HotkeyRowViewModel.Label));
        _settings.Startup.Hint.Should().Be("Stays hidden next to the clock");
        _settings.ReportStatus.Should().Be("Creates a .zip on the desktop to send to support");
    }

    [Fact]
    public void A_row_without_shortcut_says_so_in_the_current_language()
    {
        var undo = _settings.DrawingRows.Single(row => row.Action == HotkeyAction.Undo);
        undo.RemoveCommand.Execute(null);
        undo.Refresh();

        _language.Select(LanguageChoice.English);

        undo.ChordText.Should().Be("No shortcut");
    }

    [Fact]
    public void A_conflict_message_is_rebuilt_in_the_new_language()
    {
        var undo = _settings.DrawingRows.Single(row => row.Action == HotkeyAction.Undo);
        undo.StartCaptureCommand.Execute(null);
        undo.CaptureCommand.Execute(HotkeyMap.Defaults.ChordOf(HotkeyAction.Clear));
        undo.Message.Should().Be("Ya la usa Limpiar todo");

        _language.Select(LanguageChoice.English);

        undo.Message.Should().Be("Already used by Clear all");
    }

    public void Dispose()
    {
        _settings.Dispose();
        _coordinator.Dispose();
    }
}
