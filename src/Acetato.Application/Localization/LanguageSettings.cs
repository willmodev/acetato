using Acetato.Application.Abstractions;

namespace Acetato.Application.Localization;

/// <summary>
/// El idioma de Acetato (HU-39): la elección del bloque «Idioma» de Ajustes y el idioma que
/// resulta de ella. Lee la elección guardada al crearse, así que se crea al arrancar, antes
/// de cualquier texto o aviso. <see cref="Changed"/> se dispara solo cuando cambia el idioma
/// que se muestra: pasar de «English» a «Como Windows» con Windows en inglés guarda la
/// elección, pero no rehace ningún texto.
/// </summary>
public sealed class LanguageSettings
{
    private readonly ILanguageStore _store;
    private readonly ISystemLanguage _system;

    public LanguageSettings(ILanguageStore store, ISystemLanguage system)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(system);
        _store = store;
        _system = system;
        Choice = store.Load();
    }

    /// <summary>Se dispara cuando cambia <see cref="Current"/>.</summary>
    public event EventHandler? Changed;

    /// <summary>Lo elegido en Ajustes.</summary>
    public LanguageChoice Choice { get; private set; }

    /// <summary>El idioma que se muestra.</summary>
    public UiLanguage Current => Resolve(Choice, _system.IsSpanish);

    /// <summary>
    /// Idioma que se muestra con <paramref name="choice"/>: «Como Windows» da español con
    /// Windows en español y, con cualquier otro idioma, inglés.
    /// </summary>
    public static UiLanguage Resolve(LanguageChoice choice, bool windowsIsSpanish) => choice switch
    {
        LanguageChoice.Spanish => UiLanguage.Spanish,
        LanguageChoice.English => UiLanguage.English,
        _ => windowsIsSpanish ? UiLanguage.Spanish : UiLanguage.English,
    };

    /// <summary>Aplica y guarda <paramref name="choice"/>. Elegir lo mismo no hace nada.</summary>
    public void Select(LanguageChoice choice)
    {
        if (choice == Choice)
        {
            return;
        }

        var before = Current;
        Choice = choice;
        _store.Save(choice);
        if (Current != before)
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
