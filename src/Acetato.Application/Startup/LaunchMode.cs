namespace Acetato.Application.Startup;

/// <summary>
/// Cómo se abrió Acetato (HU-37), leído de la línea de comandos con
/// <see cref="LaunchArguments.Parse"/>.
/// </summary>
public enum LaunchMode
{
    /// <summary>Abierto a mano: arranca visible y en modo dibujo (HU-24).</summary>
    Normal,

    /// <summary>
    /// Abierto por Windows al iniciar sesión: sin capa ni barra, solo el ícono de la
    /// bandeja. Los atajos y la regla de una sola copia funcionan igual.
    /// </summary>
    Background,
}
