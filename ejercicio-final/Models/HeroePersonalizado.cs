using RpgConsola.Interfaces;

namespace RpgConsola.Models;

/// <summary>
/// Clase extensible para héroes creados por comando dentro del juego (como Paladín u otras clases personalizadas),
/// persistible en SQLite sin requerir recompilación previa.
/// </summary>
public class HeroePersonalizado : Personaje
{
    public override string ClaseHeroe { get; }
    public override string NombreHabilidadEspecial { get; }
    public double MultiplicadorHabilidad { get; }
    public int CuracionHabilidad { get; }

    public HeroePersonalizado(
        string nombre,
        string claseHeroe,
        int vidaMaxima = 135,
        int ataqueBase = 15,
        string? nombreHabilidad = null,
        double multiplicadorHabilidad = 1.4,
        int curacionHabilidad = 22)
        : base(nombre, vidaMaxima, ataqueBase)
    {
        ClaseHeroe = string.IsNullOrWhiteSpace(claseHeroe) ? "Paladin" : claseHeroe.Trim();
        MultiplicadorHabilidad = Math.Clamp(multiplicadorHabilidad, 1.0, 3.5);
        CuracionHabilidad = Math.Max(0, curacionHabilidad);
        NombreHabilidadEspecial = !string.IsNullOrWhiteSpace(nombreHabilidad)
            ? nombreHabilidad.Trim()
            : (CuracionHabilidad > 0
                ? $"Golpe Sagrado ({MultiplicadorHabilidad:0.0}x + {CuracionHabilidad} HP)"
                : $"Técnica Especial ({MultiplicadorHabilidad:0.0}x)");
    }

    public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
    {
        int danioCalculado = (int)Math.Round(AtaqueTotal * MultiplicadorHabilidad);
        int danioReal = objetivo.RecibirDanio(danioCalculado);

        if (CuracionHabilidad > 0)
        {
            int curado = Curar(CuracionHabilidad);
            return ($"✨ {Nombre} ({ClaseHeroe}) invoca {NombreHabilidadEspecial} contra {objetivo.Nombre} y sana +{curado} HP.", danioReal);
        }

        return ($"⚡ {Nombre} ({ClaseHeroe}) ejecuta {NombreHabilidadEspecial} sobre {objetivo.Nombre}.", danioReal);
    }
}
