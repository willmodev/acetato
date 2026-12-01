using Acetato.Application.Abstractions;
using Acetato.Application.Localization;
using Acetato.Domain;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Claves de los textos de Ajustes (HU-21, HU-39): estados de la combinación y motivos de
/// rechazo que se muestran en línea bajo la fila.
/// </summary>
internal static class HotkeyMessages
{
    /// <summary>Acción sin combinación.</summary>
    public const string NoChord = "Hotkey.NoChord";

    /// <summary>Fila esperando la combinación.</summary>
    public const string Capturing = "Hotkey.Capturing";

    /// <summary>Tecla fuera de la lista blanca.</summary>
    public const string UnsupportedKey = "Hotkey.UnsupportedKey";

    /// <summary>La combinación la tiene otra app o Windows.</summary>
    public const string TakenByOtherApp = "Hotkey.TakenByOtherApp";

    private const string TakenByKey = "Hotkey.TakenBy";

    /// <summary>Clave del motivo por el que la combinación no cumple las reglas.</summary>
    public static string Of(KeyChordError error) => error switch
    {
        KeyChordError.MissingModifier => "Hotkey.MissingModifier",
        KeyChordError.ShiftOnly => "Hotkey.ShiftOnly",
        _ => "Hotkey.ReservedBySystem",
    };

    /// <summary>Conflicto con otra acción de Acetato, en el idioma de <paramref name="texts"/>.</summary>
    public static string TakenBy(HotkeyAction owner, TextCatalog texts)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return texts.Format(TakenByKey, HotkeyActionLabels.Of(owner, texts));
    }
}
