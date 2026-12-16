using RpgConsola.Interfaces;

namespace RpgConsola.Models;

/// <summary>
/// Clase Guerrero: ya completamente implementada como referencia.
/// Alta resistencia gracias a su Armadura y golpe físico potente.
/// </summary>
public class Guerrero : Personaje
{
    public int Armadura { get; private set; }

    public override string ClaseHeroe => "Guerrero";
    public override string NombreHabilidadEspecial => "Golpe Devastador (1.8x ATK)";

    public Guerrero(string nombre)
        : base(nombre, vidaMaxima: 130, ataqueBase: 16)
    {
        Armadura = 4;
    }

    public override int RecibirDanio(int cantidad)
    {
        int danioMitigado = Math.Max(1, cantidad - Armadura);
        return base.RecibirDanio(danioMitigado);
    }

    public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
    {
        int danioCalculado = (int)Math.Round(AtaqueTotal * 1.8);
        int danioReal = objetivo.RecibirDanio(danioCalculado);
        return ($"⚔️ {Nombre} desata ¡GOLPE DEVASTADOR! sobre {objetivo.Nombre}.", danioReal);
    }

    protected override void SubirDeNivel()
    {
        base.SubirDeNivel();
        Armadura += 1;
    }

    internal void RestaurarArmaduraNatural(int armadura)
    {
        Armadura = Math.Max(0, armadura);
    }

    public override string ObtenerResumenEstado()
        => $"{base.ObtenerResumenEstado()} | Armadura: {Armadura}";
}
