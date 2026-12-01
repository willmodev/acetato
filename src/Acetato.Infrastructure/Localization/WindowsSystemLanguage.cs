using System.Globalization;
using Acetato.Application.Abstractions;
using Acetato.Application.Localization;

namespace Acetato.Infrastructure.Localization;

/// <summary>
/// El idioma de pantalla de Windows para «Como Windows» (HU-39). Lo lee una sola vez, al
/// crearse: Windows pide cerrar sesión para cambiarlo, así que no hace falta seguirlo.
/// </summary>
public sealed class WindowsSystemLanguage : ISystemLanguage
{
    public WindowsSystemLanguage()
        : this(CultureInfo.CurrentUICulture.Name)
    {
    }

    /// <summary>Con un nombre de idioma dado («es-CO», «en-US»), para los tests.</summary>
    public WindowsSystemLanguage(string cultureName) => IsSpanish = CultureNames.IsSpanish(cultureName);

    public bool IsSpanish { get; }
}
