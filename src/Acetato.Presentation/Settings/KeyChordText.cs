using System.Globalization;
using Acetato.Application.Localization;
using Acetato.Domain;

namespace Acetato.Presentation.Settings;

/// <summary>
/// Texto de una combinación para la UI (HU-21), con los nombres de teclas del idioma
/// vigente (HU-39): «Ctrl+Mayús+Retroceso» en español, «Ctrl+Shift+Backspace» en inglés.
/// Los nombres que cambian salen de los archivos de textos (claves «Key.*»); Ctrl, Alt,
/// Win, Esc, las flechas y Num 0–9 se escriben igual en los dos. El formato invariante de
/// settings.json vive en <see cref="KeyChord.ToString"/>.
/// </summary>
internal static class KeyChordText
{
    private const string Separator = "+";

    private static readonly (HotkeyModifiers Flag, string? Key, string Name)[] Modifiers =
    [
        (HotkeyModifiers.Ctrl, null, "Ctrl"),
        (HotkeyModifiers.Alt, null, "Alt"),
        (HotkeyModifiers.Shift, "Key.Shift", "Shift"),
        (HotkeyModifiers.Win, null, "Win"),
    ];

    // Teclas cuyo nombre depende del idioma: su clave en los archivos de textos.
    private static readonly Dictionary<HotkeyKey, string> TranslatedKeys = new()
    {
        [HotkeyKey.Space] = "Key.Space",
        [HotkeyKey.Back] = "Key.Back",
        [HotkeyKey.Delete] = "Key.Delete",
        [HotkeyKey.Home] = "Key.Home",
        [HotkeyKey.End] = "Key.End",
        [HotkeyKey.PageUp] = "Key.PageUp",
        [HotkeyKey.PageDown] = "Key.PageDown",
    };

    private static readonly Dictionary<HotkeyKey, string> FixedNames = BuildFixedNames();

    /// <summary>Texto de la combinación completa en <paramref name="language"/>.</summary>
    public static string Format(KeyChord chord, UiLanguage language)
    {
        var parts = Modifiers
            .Where(modifier => chord.Modifiers.HasFlag(modifier.Flag))
            .Select(modifier => modifier.Key is { } key ? TextCatalog.Get(key, language) : modifier.Name)
            .Append(KeyName(chord.Key, language));
        return string.Join(Separator, parts);
    }

    /// <summary>Nombre de la tecla final en <paramref name="language"/> (letras, F1–F12 e Insert tal cual).</summary>
    public static string KeyName(HotkeyKey key, UiLanguage language)
    {
        if (TranslatedKeys.TryGetValue(key, out string? textKey))
        {
            return TextCatalog.Get(textKey, language);
        }

        return FixedNames.TryGetValue(key, out string? name) ? name : key.ToString();
    }

    private static Dictionary<HotkeyKey, string> BuildFixedNames()
    {
        var names = new Dictionary<HotkeyKey, string>
        {
            [HotkeyKey.Left] = "←",
            [HotkeyKey.Up] = "↑",
            [HotkeyKey.Right] = "→",
            [HotkeyKey.Down] = "↓",
            [HotkeyKey.Escape] = "Esc",
        };
        for (int digit = 0; digit <= 9; digit++)
        {
            names[HotkeyKey.D0 + digit] = digit.ToString(CultureInfo.InvariantCulture);
            names[HotkeyKey.NumPad0 + digit] = $"Num {digit}";
        }

        return names;
    }
}
