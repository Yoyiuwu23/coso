using RpgConsola.Models;

namespace RpgConsola.Interfaces;

/// <summary>
/// Contrato para objetos consumibles que un personaje puede usar.
/// </summary>
public interface IUsable
{
    string Nombre { get; }
    string Usar(Personaje usuario);
}
