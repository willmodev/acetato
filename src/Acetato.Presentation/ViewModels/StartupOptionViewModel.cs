using Acetato.Application.Abstractions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// Bloque «Inicio» de Ajustes (HU-37): el interruptor «Abrir al iniciar Windows» y su pista.
/// Muestra lo que Windows tiene guardado al abrir Ajustes. Si Windows no acepta el cambio,
/// el interruptor vuelve a su posición y la pista dice <see cref="RefusedHint"/>.
/// </summary>
public sealed partial class StartupOptionViewModel : ObservableObject
{
    /// <summary>Pista de siempre.</summary>
    public const string DefaultHint = "Se queda escondido junto al reloj";

    /// <summary>Pista cuando Windows no aceptó el cambio.</summary>
    public const string RefusedHint = "No se pudo cambiar";

    private readonly IStartupRegistration _registration;
    private bool _isEnabled;

    /// <summary>Pista bajo el interruptor.</summary>
    [ObservableProperty]
    private string _hint = DefaultHint;

    public StartupOptionViewModel(IStartupRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);
        _registration = registration;
        _isEnabled = registration.IsEnabled;
    }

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

    private bool TryChange(bool enable)
    {
        bool changed = enable ? _registration.TryEnable() : _registration.TryDisable();
        Hint = changed ? DefaultHint : RefusedHint;
        return changed;
    }
}
