using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Bloque «Inicio» de Ajustes (HU-37): el interruptor «Abrir al iniciar Windows» y su pista.
/// Muestra lo que Windows tiene guardado al abrir Ajustes. Si Windows no acepta el cambio,
/// el interruptor vuelve a su posición y la pista dice <see cref="RefusedHint"/>. La pista
/// guarda su clave y se rehace en el idioma vigente (HU-39).
/// </summary>
public sealed class StartupOptionViewModel : ObservableObject
{
    /// <summary>Clave de la pista de siempre.</summary>
    public const string DefaultHint = "Settings.StartupHint";

    /// <summary>Clave de la pista cuando Windows no aceptó el cambio.</summary>
    public const string RefusedHint = "Settings.StartupRefused";

    private readonly IStartupRegistration _registration;
    private readonly TextCatalog _texts;
    private bool _isEnabled;
    private string _hintKey = DefaultHint;

    public StartupOptionViewModel(IStartupRegistration registration, TextCatalog texts)
    {
        ArgumentNullException.ThrowIfNull(registration);
        ArgumentNullException.ThrowIfNull(texts);
        _registration = registration;
        _texts = texts;
        _isEnabled = registration.IsEnabled;
    }

    /// <summary>Pista bajo el interruptor, en el idioma vigente.</summary>
    public string Hint => _texts.Get(_hintKey);

    /// <summary>
    /// Encendido, Windows abre Acetato escondido al iniciar sesión. Cambiarlo no abre ni
    /// esconde nada ahora: solo cuenta en el próximo inicio de sesión.
    /// </summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (value != _isEnabled && TryChange(value))
            {
                _isEnabled = value;
            }

            // Siempre avisa: si Windows se negó, el interruptor tiene que volver atrás.
            OnPropertyChanged();
        }
    }

    /// <summary>Rehace la pista en el idioma vigente.</summary>
    public void RefreshTexts() => OnPropertyChanged(nameof(Hint));

    private bool TryChange(bool enable)
    {
        bool changed = enable ? _registration.TryEnable() : _registration.TryDisable();
        _hintKey = changed ? DefaultHint : RefusedHint;
        RefreshTexts();
        return changed;
    }
}
