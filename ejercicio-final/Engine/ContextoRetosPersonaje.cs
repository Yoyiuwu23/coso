using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Engine;

/// <summary>
/// Delegados compilados por Roslyn y activos únicamente para una instancia concreta de héroe.
/// Permite que cada personaje guardado en SQLite conserve sus propios retos desbloqueados.
/// </summary>
public sealed class ContextoRetosPersonaje
{
    internal Action<Personaje>? SubirDeNivel { get; set; }
    internal Func<Mago, ICombate, (string Mensaje, int Danio)>? HabilidadMago { get; set; }
    internal Func<Arquero, ICombate, (string Mensaje, int Danio)>? HabilidadArquero { get; set; }
    internal Func<Pocion, Personaje, string>? PocionUsar { get; set; }
    internal Action<Personaje, Enemigo, Action<Personaje, Enemigo>?>? NotificarEnemigoDerrotado { get; set; }
    internal Func<Armadura, double, bool>? MejorarArmadura { get; set; }

    public HashSet<string> RetosActivosIds { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void Limpiar()
    {
        SubirDeNivel = null;
        HabilidadMago = null;
        HabilidadArquero = null;
        PocionUsar = null;
        NotificarEnemigoDerrotado = null;
        MejorarArmadura = null;
        RetosActivosIds.Clear();
    }

    public void CopiarDesde(ContextoRetosPersonaje origen, Inventario<Item> invOrigen, Inventario<Item> invDestino)
    {
        SubirDeNivel = origen.SubirDeNivel;
        HabilidadMago = origen.HabilidadMago;
        HabilidadArquero = origen.HabilidadArquero;
        PocionUsar = origen.PocionUsar;
        NotificarEnemigoDerrotado = origen.NotificarEnemigoDerrotado;
        MejorarArmadura = origen.MejorarArmadura;
        invDestino.ObtenerPorTipoCustom = invOrigen.ObtenerPorTipoCustom;
        invDestino.ValorTotalCustom = invOrigen.ValorTotalCustom;

        RetosActivosIds.Clear();
        foreach (string id in origen.RetosActivosIds)
            RetosActivosIds.Add(id);
    }
}
