namespace Acetato.Application.Abstractions;

/// <summary>
/// Abre una página web en el navegador del usuario, como «Administrar suscripción» en
/// Ajustes (HU-40). El adaptador vive en Infrastructure y nunca lanza: si Windows no puede
/// abrir el navegador, lo anota en el registro.
/// </summary>
public interface IWebLinkLauncher
{
    /// <summary>Abre <paramref name="address"/> en el navegador predeterminado.</summary>
    public void Open(Uri address);
}
