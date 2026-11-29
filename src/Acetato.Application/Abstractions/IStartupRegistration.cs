namespace Acetato.Application.Abstractions;

/// <summary>
/// Puerto de «Abrir al iniciar Windows» (HU-37). Lo guarda Windows, no
/// <c>settings.json</c>: así Ajustes muestra lo que Windows tiene de verdad, también si
/// el usuario lo apagó desde el Administrador de tareas. Vale solo para el usuario actual.
/// </summary>
public interface IStartupRegistration
{
    /// <summary>
    /// <c>true</c> si Windows va a abrir Acetato al iniciar sesión: está en la lista de
    /// arranque y no está desactivado en el Administrador de tareas.
    /// </summary>
    public bool IsEnabled { get; }

    /// <summary>
    /// Agrega Acetato a la lista de arranque, escondido, y quita la marca de desactivado
    /// del Administrador de tareas. <c>false</c> si Windows no aceptó el cambio.
    /// </summary>
    public bool TryEnable();

    /// <summary>Quita Acetato de la lista de arranque. <c>false</c> si Windows no aceptó el cambio.</summary>
    public bool TryDisable();

    /// <summary>
    /// Si Acetato está en la lista de arranque con otra dirección (cambió de carpeta),
    /// la corrige. Si no está, no hace nada. Nunca lanza.
    /// </summary>
    public void RefreshPath();
}
