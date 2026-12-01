using System.Windows.Controls;
using System.Windows.Data;
using Acetato.Application.Localization;
using Acetato.Presentation.Localization;
using FluentAssertions;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Puente de textos (HU-39): un texto enlazado cambia solo al cambiar el idioma. Usa su
/// propio puente para no cambiar el idioma de las demás pruebas de pantallas.
/// </summary>
public sealed class TranslationsTests
{
    [Fact]
    public void Without_catalog_it_gives_spanish()
    {
        new Translations()["Tray.Exit"].Should().Be("Salir");
    }

    [Fact]
    public void A_bound_text_changes_with_the_language()
    {
        var settings = TestLanguage.Create(LanguageChoice.Spanish);
        var translations = new Translations();
        translations.Attach(new TextCatalog(settings));

        var (before, after) = WpfTestHost.Run(() =>
        {
            var text = new TextBlock();
            text.SetBinding(TextBlock.TextProperty, new Binding("[Tray.Exit]") { Source = translations });
            string spanish = text.Text;
            settings.Select(LanguageChoice.English);
            return (spanish, text.Text);
        });

        before.Should().Be("Salir");
        after.Should().Be("Exit");
    }

    [Fact]
    public void The_markup_extension_binds_the_key_to_the_shared_bridge()
    {
        var binding = (Binding)new TExtension("Tray.Exit").ProvideValue(null!);

        binding.Source.Should().BeSameAs(Translations.Current);
        binding.Path.Path.Should().Be("[Tray.Exit]");
        binding.Mode.Should().Be(BindingMode.OneWay);
    }
}
