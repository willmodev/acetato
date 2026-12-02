using Acetato.Application.Abstractions;
using Acetato.Application.Hotkeys;
using Acetato.Application.Localization;
using Acetato.Domain;
using Acetato.Presentation.Settings;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Crea los tooltips de la barra (HU-22) y les pone el nombre en el idioma vigente y el
/// atajo vigente de su acción. Al cambiar un atajo en Ajustes (o al cargarse los guardados
/// al arrancar) el coordinador avisa; al cambiar el idioma (HU-39) avisa el catálogo. En
/// los dos casos todos se actualizan sin reiniciar. Los atajos fijos (Esc del Puntero,
/// HU-24) no salen del mapa sino de <see cref="FixedHotkeys"/>.
/// </summary>
public sealed class ToolbarShortcuts : IDisposable
{
    private readonly HotkeyCoordinator _coordinator;
    private readonly List<ShortcutHint> _hints = [];

    public ToolbarShortcuts(HotkeyCoordinator coordinator, TextCatalog texts)
    {
        ArgumentNullException.ThrowIfNull(coordinator);
        ArgumentNullException.ThrowIfNull(texts);
        _coordinator = coordinator;
        Texts = texts;
        _coordinator.Changed += OnChanged;
        Texts.Changed += OnChanged;
    }

    /// <summary>Los textos en el idioma vigente, para quien arma filas con estos tooltips.</summary>
    public TextCatalog Texts { get; }

    /// <summary>Tooltip con el nombre de <paramref name="labelKey"/> y, si <paramref name="action"/> tiene atajo, la combinación.</summary>
    public ShortcutHint Hint(string labelKey, HotkeyAction? action = null)
    {
        var hint = new ShortcutHint(labelKey, action);
        Refresh(hint);
        _hints.Add(hint);
        return hint;
    }

    public void Dispose()
    {
        _coordinator.Changed -= OnChanged;
        Texts.Changed -= OnChanged;
    }

    private void OnChanged(object? sender, EventArgs e)
    {
        foreach (var hint in _hints)
        {
            Refresh(hint);
        }
    }

    private void Refresh(ShortcutHint hint)
    {
        hint.Label = Texts.Get(hint.LabelKey);
        hint.Shortcut = hint.Action is { } action && ChordOf(action) is { } chord
            ? KeyChordText.Format(chord, Texts.Language)
            : null;
    }

    private KeyChord? ChordOf(HotkeyAction action) =>
        FixedHotkeys.ChordOf(action) ?? _coordinator.Map.ChordOf(action);
}
