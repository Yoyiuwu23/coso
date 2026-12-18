using RpgConsola.Interfaces;

namespace RpgConsola.Models;

/// <summary>
/// Clase Arquero: especialista en precisión y golpes críticos.
/// </summary>
public class Arquero : Personaje
{
    private static readonly Random _rng = new();

    public double ProbabilidadCritico { get; private set; } = 0.60;

    public override string ClaseHeroe => "Arquero";
    public override string NombreHabilidadEspecial => "Flecha Precisa (60% Crítico)";

    public Arquero(string nombre)
        : base(nombre, vidaMaxima: 105, ataqueBase: 14)
    {
    }

    public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
    {
        if (RetosActivos.HabilidadArquero is { } retoPersonalizado)
            return retoPersonalizado(this, objetivo);

        // =========================================================================
        // TODO (RETO 2B - Herencia y Polimorfismo):
        // 1. Determina si es golpe crítico: bool esCritico = _rng.NextDouble() < ProbabilidadCritico;
        // 2. Si es crítico:
        //    - danioCalculado = (int)Math.Round(AtaqueTotal * 2.5);
        //    - Aplica objetivo.RecibirDanio(danioCalculado)
        //    - Devuelve ($"🎯 ¡GOLPE CRÍTICO! {Nombre} atraviesa a {objetivo.Nombre} con Flecha Precisa.", danioReal)
        // 3. Si no es crítico:
        //    - danioCalculado = (int)Math.Round(AtaqueTotal * 1.3);
        //    - Aplica objetivo.RecibirDanio(danioCalculado)
        //    - Devuelve ($"🏹 {Nombre} dispara Flecha Precisa contra {objetivo.Nombre}.", danioReal)
        // =========================================================================

        int danio = Atacar(objetivo);
        return ($"⚠️ [TODO Reto 2B] {Nombre} dispara una flecha normal (habilidad pendiente).", danio);
    }

    public override string ObtenerResumenEstado()
        => $"{base.ObtenerResumenEstado()} | Crítico: {(int)(ProbabilidadCritico * 100)}%";
}
