using Acetato.Application.Abstractions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Contenido del tooltip de un botón de la barra (HU-22): el nombre y, si la
/// acción del botón tiene atajo, su combinación («Lápiz  Ctrl+P»). El nombre sale
/// de su clave en los archivos de textos (HU-39). Los dos los mantiene al día
/// <see cref="ToolbarShortcuts"/>, al cambiar un atajo o el idioma.
/// </summary>
public sealed partial class ShortcutHint : ObservableObject
{
    public ShortcutHint(string labelKey, HotkeyAction? action)
    {
        LabelKey = labelKey;
        Action = action;
    }

    /// <summary>Clave del nombre del botón en los archivos de textos.</summary>
    public string LabelKey { get; }

    /// <summary>Acción con atajo que dispara el botón; <c>null</c> si no tiene.</summary>
    public HotkeyAction? Action { get; }

    /// <summary>Nombre del botón en el idioma vigente.</summary>
    [ObservableProperty]
    private string _label = string.Empty;

    /// <summary>Texto de la combinación actual; <c>null</c> = solo se muestra el nombre.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasShortcut))]
    private string? _shortcut;

    /// <summary>Hay atajo que mostrar.</summary>
    public bool HasShortcut => Shortcut is not null;

    /// <summary>Texto plano del tooltip (accesibilidad y respaldo sin plantilla).</summary>
    public override string ToString() => HasShortcut ? $"{Label}  {Shortcut}" : Label;
}
