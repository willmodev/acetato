using System.ComponentModel;
using Acetato.Application.Localization;
using Acetato.Presentation.Settings;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Una fila de la tarjeta de bienvenida (HU-38): la tecla vigente y lo que hace. La tecla
/// y el nombre salen del mismo <see cref="ShortcutHint"/> que los tooltips de la barra, así
/// que cambian solos cuando el usuario cambia el atajo en Ajustes o el idioma (HU-39). Sin
/// atajo, dice «Sin atajo».
/// </summary>
public sealed class WelcomeShortcutRow : ObservableObject
{
    private readonly TextCatalog _texts;
    private readonly ShortcutHint _hint;

    public WelcomeShortcutRow(TextCatalog texts, ShortcutHint hint)
    {
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(hint);
        _texts = texts;
        _hint = hint;
        _hint.PropertyChanged += OnHintChanged;
    }

    /// <summary>Tecla vigente («Ctrl+Alt+D», «Esc») o «Sin atajo».</summary>
    public string Key => _hint.Shortcut ?? _texts.Get(HotkeyMessages.NoChord);

    /// <summary>Lo que hace la tecla («Mostrar u ocultar»).</summary>
    public string Label => _hint.Label;

    // El nombre cambia con el idioma, y con él «Sin atajo»: se avisan los dos.
    private void OnHintChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (string.Equals(e.PropertyName, nameof(ShortcutHint.Shortcut), StringComparison.Ordinal)
            || string.Equals(e.PropertyName, nameof(ShortcutHint.Label), StringComparison.Ordinal))
        {
            OnPropertyChanged(nameof(Key));
            OnPropertyChanged(nameof(Label));
        }
    }
}
