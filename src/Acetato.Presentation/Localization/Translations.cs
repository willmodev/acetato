using System.ComponentModel;
using System.Windows.Data;
using Acetato.Application.Localization;

namespace Acetato.Presentation.Localization;

/// <summary>
/// Puente entre el catálogo de textos y las pantallas (HU-39). Cada texto del XAML se
/// enlaza a <c>Translations.Current["Clave"]</c> (con <see cref="TExtension"/>). Al cambiar
/// el idioma, avisa una sola vez y todos los textos enlazados se vuelven a pedir solos, sin
/// cerrar ninguna ventana. Como los enlaces llevan su origen explícito, no dependen del
/// DataContext: sirven también en el menú de la bandeja, cuyo DataContext es inestable.
/// </summary>
public sealed class Translations : INotifyPropertyChanged
{
    private static readonly PropertyChangedEventArgs AllTexts = new(Binding.IndexerName);

    private TextCatalog? _catalog;

    /// <summary>Crea un puente sin catálogo: da los textos en español hasta <see cref="Attach"/>.</summary>
    public Translations()
    {
    }

    /// <summary>
    /// El puente que usa el XAML. Hasta que la app le conecte el catálogo (al arrancar, o
    /// nunca en los tests de las pantallas), da los textos en español.
    /// </summary>
    public static Translations Current { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>El texto de <paramref name="key"/> en el idioma vigente.</summary>
    public string this[string key] =>
        _catalog?.Get(key) ?? TextCatalog.Get(key, UiLanguage.Spanish);

    /// <summary>Conecta el catálogo de la app y rehace los textos ya enlazados.</summary>
    public void Attach(TextCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if (_catalog is not null)
        {
            _catalog.Changed -= OnLanguageChanged;
        }

        _catalog = catalog;
        _catalog.Changed += OnLanguageChanged;
        RaiseAllTexts();
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RaiseAllTexts();

    private void RaiseAllTexts() => PropertyChanged?.Invoke(this, AllTexts);
}
