using System.Globalization;
using System.Resources;

namespace Acetato.Application.Localization;

/// <summary>
/// Los textos de Acetato en el idioma vigente (HU-39). Salen de dos archivos de textos con
/// las mismas claves: <c>Texts.resx</c> (español, el idioma base) y <c>Texts.en.resx</c>
/// (inglés). Lo usan las pantallas y los avisos de Windows, por eso vive en Application.
/// Si a un texto en inglés le faltara su clave, sale el español en vez de un hueco.
/// </summary>
public sealed class TextCatalog
{
    private static readonly ResourceManager Texts =
        new("Acetato.Application.Localization.Texts", typeof(TextCatalog).Assembly);

    private readonly LanguageSettings _settings;

    public TextCatalog(LanguageSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;
    }

    /// <summary>Se dispara cuando cambia el idioma que se muestra.</summary>
    public event EventHandler? Changed
    {
        add => _settings.Changed += value;
        remove => _settings.Changed -= value;
    }

    /// <summary>El idioma que se muestra.</summary>
    public UiLanguage Language => _settings.Current;

    /// <summary>El texto de <paramref name="key"/> en el idioma vigente.</summary>
    public string Get(string key) => Get(key, Language);

    /// <summary>El texto de <paramref name="key"/> con <paramref name="args"/> en sus huecos ({0}, {1}…).</summary>
    public string Format(string key, params object[] args) =>
        string.Format(CultureInfo.InvariantCulture, Get(key), args);

    /// <summary>
    /// El texto de <paramref name="key"/> en <paramref name="language"/>. Una clave que no
    /// existe devuelve la propia clave, para que el olvido se vea en pantalla.
    /// </summary>
    public static string Get(string key, UiLanguage language) =>
        Texts.GetString(key, CultureOf(language)) ?? key;

    // El español es el idioma base: se pide sin cultura y no hace falta crear ninguna.
    private static CultureInfo CultureOf(UiLanguage language) =>
        language == UiLanguage.English ? CultureInfo.GetCultureInfo("en") : CultureInfo.InvariantCulture;
}
