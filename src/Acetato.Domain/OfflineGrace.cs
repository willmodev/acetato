namespace Acetato.Domain;

/// <summary>
/// Regla pura de la nota guardada (HU-40): cuando no se puede preguntar por la
/// suscripción, la última respuesta sigue valiendo durante <see cref="Limit"/>.
/// Una nota fechada en el futuro no vale, para que atrasar el reloj de Windows no
/// estire la prueba.
/// </summary>
public static class OfflineGrace
{
    /// <summary>Cuánto vale una nota sin poder volver a preguntar.</summary>
    public static readonly TimeSpan Limit = TimeSpan.FromDays(7);

    /// <summary>
    /// Verdadero si la nota confirmada en <paramref name="confirmedAt"/> tiene entre cero
    /// y <see cref="Limit"/> de antigüedad en <paramref name="now"/>.
    /// </summary>
    public static bool IsUsable(DateTimeOffset confirmedAt, DateTimeOffset now)
    {
        var age = now - confirmedAt;
        return age >= TimeSpan.Zero && age <= Limit;
    }
}
