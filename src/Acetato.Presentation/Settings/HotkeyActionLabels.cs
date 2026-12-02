using Acetato.Application.Abstractions;
using Acetato.Application.Localization;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Nombre de cada acción con atajo (HU-21), tal como se lista en Ajustes, en el idioma
/// vigente (HU-39). La clave de cada una es «Action.» más el nombre de la acción.
/// </summary>
internal static class HotkeyActionLabels
{
    /// <summary>Clave del nombre de <paramref name="action"/> en los archivos de textos.</summary>
    public static string KeyOf(HotkeyAction action) => $"Action.{action}";

    /// <summary>Nombre de la acción en el idioma de <paramref name="texts"/>.</summary>
    public static string Of(HotkeyAction action, TextCatalog texts)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return texts.Get(KeyOf(action));
    }
}
