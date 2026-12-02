using System.Windows.Data;
using System.Windows.Markup;

namespace Acetato.Presentation.Localization;

/// <summary>
/// Forma corta de escribir en XAML «el texto de esta clave» (HU-39):
/// <c>Text="{loc:T Settings.Title}"</c>. Devuelve un enlace a
/// <see cref="Translations.Current"/>, así que el texto cambia solo con el idioma. Las
/// claves no llevan comas: el enlace las tomaría como dos argumentos.
/// </summary>
[MarkupExtensionReturnType(typeof(object))]
public sealed class TExtension : MarkupExtension
{
    public TExtension()
    {
    }

    public TExtension(string key) => Key = key;

    /// <summary>Clave del texto en los archivos de textos.</summary>
    [ConstructorArgument("key")]
    public string Key { get; set; } = string.Empty;

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var binding = new Binding($"[{Key}]")
        {
            Source = Translations.Current,
            Mode = BindingMode.OneWay,
        };
        return binding.ProvideValue(serviceProvider);
    }
}
