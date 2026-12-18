using RpgConsola.Interfaces;

namespace RpgConsola.Models;

/// <summary>
/// Clase Mago: usa Maná para lanzar hechizos devastadores.
/// </summary>
public class Mago : Personaje
{
    private int _mana;

    public int ManaMaximo { get; private set; } = 60;
    public int Mana
    {
        get => _mana;
        private set => _mana = Math.Clamp(value, 0, ManaMaximo);
    }

    public override string ClaseHeroe => "Mago";
    public override string NombreHabilidadEspecial => "Bola de Fuego (20 Maná)";

    public Mago(string nombre)
        : base(nombre, vidaMaxima: 90, ataqueBase: 12)
    {
        Mana = ManaMaximo;
    }

    public void RegenerarMana(int cantidad)
    {
        if (cantidad > 0)
            Mana += cantidad;
    }

    public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
    {
        if (RetosActivos.HabilidadMago is { } retoPersonalizado)
            return retoPersonalizado(this, objetivo);

        // =========================================================================
        // TODO (RETO 2A - Herencia y Polimorfismo):
        // 1. Define const int costoMana = 20.
        // 2. Si Mana < costoMana:
        //    - Ejecuta un ataque básico: int danioBasico = Atacar(objetivo);
        //    - Devuelve ($"💨 {Nombre} no tiene maná suficiente y lanza un ataque básico.", danioBasico)
        // 3. Si tiene maná suficiente:
        //    - Resta costoMana de Mana.
        //    - Calcula el daño mágico: int danioMagico = AtaqueTotal * 2 + 12;
        //    - Aplica el daño con objetivo.RecibirDanio(danioMagico).
        //    - Devuelve ($"🔥 {Nombre} conjura ¡BOLA DE FUEGO! (Maná: {Mana}/{ManaMaximo})", danioReal)
        // =========================================================================

        int danio = Atacar(objetivo);
        return ($"⚠️ [TODO Reto 2A] {Nombre} intenta lanzar Bola de Fuego pero usa ataque básico.", danio);
    }

    protected override void SubirDeNivel()
    {
        base.SubirDeNivel();
        ManaMaximo += 15;
        Mana = ManaMaximo;
    }

    internal void EstablecerManaDirecto(int nuevoMana)
    {
        Mana = nuevoMana;
    }

    internal void RestaurarMana(int manaMaximo, int mana)
    {
        ManaMaximo = Math.Max(1, manaMaximo);
        Mana = Math.Clamp(mana, 0, ManaMaximo);
    }

    public override string ObtenerResumenEstado()
        => $"{base.ObtenerResumenEstado()} | Maná: {Mana}/{ManaMaximo}";
}
