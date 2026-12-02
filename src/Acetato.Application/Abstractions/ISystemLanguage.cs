namespace Acetato.Application.Abstractions;

/// <summary>
/// El idioma de pantalla de Windows, para «Como Windows» (HU-39). Se lee una sola vez, al
/// arrancar: Windows pide cerrar sesión para cambiarlo.
/// </summary>
public interface ISystemLanguage
{
    /// <summary><c>true</c> si Windows está en cualquier variante de español.</summary>
    public bool IsSpanish { get; }
}
