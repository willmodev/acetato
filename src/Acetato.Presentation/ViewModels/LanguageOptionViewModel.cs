using Acetato.Application.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Bloque «Idioma» de Ajustes (HU-39): tres botones pegados, «Como Windows | Español |
/// English». Cada uno es una propiedad que se enciende al tocarlo: aplica la elección al
/// momento y la guarda. Al abrir Ajustes, la marcada es la guardada. Apagar una a mano no
/// hace nada: siempre hay una elegida.
/// </summary>
public sealed class LanguageOptionViewModel : ObservableObject
{
    private readonly LanguageSettings _settings;

    public LanguageOptionViewModel(LanguageSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;
    }

    /// <summary>«Como Windows».</summary>
    public bool IsSystem
    {
        get => Is(LanguageChoice.System);
        set => Choose(LanguageChoice.System, value);
    }

    /// <summary>«Español».</summary>
    public bool IsSpanish
    {
        get => Is(LanguageChoice.Spanish);
        set => Choose(LanguageChoice.Spanish, value);
    }

    /// <summary>«English».</summary>
    public bool IsEnglish
    {
        get => Is(LanguageChoice.English);
        set => Choose(LanguageChoice.English, value);
    }

    private bool Is(LanguageChoice choice) => _settings.Choice == choice;

    private void Choose(LanguageChoice choice, bool selected)
    {
        if (selected)
        {
            _settings.Select(choice);
        }

        // Los tres a la vez: el botón que se apagó vuelve a su estado si no hubo cambio.
        OnPropertyChanged(nameof(IsSystem));
        OnPropertyChanged(nameof(IsSpanish));
        OnPropertyChanged(nameof(IsEnglish));
    }
}
