using System.ComponentModel;
using Acetato.Presentation.Localization;
using Acetato.Presentation.Settings;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Una fila de la tarjeta de bienvenida (HU-38): la tecla vigente y lo que hace. La tecla
/// sale del mismo <see cref="ShortcutHint"/> que los tooltips de la barra, así que cambia
/// sola cuando el usuario cambia el atajo en Ajustes. Sin atajo, dice «Sin atajo».
/// </summary>
public sealed class WelcomeShortcutRow : ObservableObject
{
    private readonly ShortcutHint _hint;

    public WelcomeShortcutRow(ShortcutHint hint)
    {
        ArgumentNullException.ThrowIfNull(hint);
        _hint = hint;
        _hint.PropertyChanged += OnHintChanged;
    }

    /// <summary>Tecla vigente («Ctrl+Alt+D», «Esc») o «Sin atajo».</summary>
    public string Key => _hint.Shortcut ?? Translations.Current[HotkeyMessages.NoChord];

    /// <summary>Lo que hace la tecla («Mostrar u ocultar»).</summary>
    public string Label => _hint.Label;

    private void OnHintChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (string.Equals(e.PropertyName, nameof(ShortcutHint.Shortcut), StringComparison.Ordinal))
        {
            OnPropertyChanged(nameof(Key));
        }
    }
}
