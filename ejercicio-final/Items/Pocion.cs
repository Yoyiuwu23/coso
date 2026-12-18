using RpgConsola.Interfaces;
using RpgConsola.Models;

namespace RpgConsola.Items;

/// <summary>
/// Poción curativa consumible. Implementa la interfaz IUsable.
/// </summary>
public class Pocion : Item, IUsable
{
    public int PuntosCuracion { get; }

    public Pocion(string nombre, int puntosCuracion, Rareza rareza = Rareza.Comun, int precio = 15)
        : base(nombre, rareza, precio)
    {
        PuntosCuracion = Math.Max(1, puntosCuracion);
    }

    public string Usar(Personaje usuario)
    {
        if (usuario.RetosActivos.PocionUsar is { } retoPersonalizado)
            return retoPersonalizado(this, usuario);

        // =========================================================================
        // TODO (RETO 3 - Interfaces y Composición):
        // 1. Llama a usuario.Curar(PuntosCuracion) y guarda cuántos HP reales recuperó.
        // 2. Devuelve un mensaje claro indicando cuántos HP recuperó el usuario.
        //    Ejemplo: $"🧪 {usuario.Nombre} bebe {Nombre} y recupera {curado} HP."
        // =========================================================================

        return $"⚠️ [TODO Reto 3] {usuario.Nombre} intenta beber {Nombre}, pero aún no cura vida.";
    }

    public override string ToString() => $"{Nombre} (+{PuntosCuracion} HP) [{Rareza}]";
}
