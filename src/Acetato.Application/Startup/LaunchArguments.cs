namespace Acetato.Application.Startup;

/// <summary>
/// Argumentos de la línea de comandos que entiende Acetato (HU-37). Windows abre
/// Acetato con <see cref="Background"/> al iniciar sesión; abierto a mano no lleva
/// ninguno.
/// </summary>
public static class LaunchArguments
{
    /// <summary>Argumento que deja Acetato escondido junto al reloj.</summary>
    public const string Background = "--background";

    /// <summary>
    /// <see cref="LaunchMode.Background"/> si alguno de los argumentos es
    /// <see cref="Background"/> (sin importar mayúsculas); si no,
    /// <see cref="LaunchMode.Normal"/>. Los demás argumentos se ignoran.
    /// </summary>
    public static LaunchMode Parse(IEnumerable<string>? args)
    {
        bool background = args?.Any(arg => string.Equals(arg?.Trim(), Background, StringComparison.OrdinalIgnoreCase)) ?? false;
        return background ? LaunchMode.Background : LaunchMode.Normal;
    }
}
