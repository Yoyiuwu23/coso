using RpgConsola.Interfaces;

namespace RpgConsola.Models;

/// <summary>
/// Clase Guerrero: ya completamente implementada como referencia.
/// Alta resistencia gracias a su Armadura y golpe físico potente que consume Energía.
/// </summary>
public class Guerrero : Personaje
{
    public const int CostoEnergiaGolpeDevastador = 25;

    private int _energia;

    public int Armadura { get; private set; }
    public int EnergiaMaxima { get; private set; } = 50;
    public int Energia
    {
        get => _energia;
        private set => _energia = Math.Clamp(value, 0, EnergiaMaxima);
    }

    public override string ClaseHeroe => "Guerrero";
    public override string NombreHabilidadEspecial => $"Golpe Devastador (1.8x ATK, {CostoEnergiaGolpeDevastador} Energía)";

    public Guerrero(string nombre)
        : base(nombre, vidaMaxima: 130, ataqueBase: 16)
    {
        Armadura = 4;
        Energia = EnergiaMaxima;
    }

    public void RegenerarEnergia(int cantidad)
    {
        if (cantidad > 0)
            Energia += cantidad;
    }

    public override int RecibirDanio(int cantidad)
    {
        int danioMitigado = Math.Max(1, cantidad - Armadura);
        return base.RecibirDanio(danioMitigado);
    }

    public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
    {
        if (Energia < CostoEnergiaGolpeDevastador)
        {
            int danioBasico = Atacar(objetivo);
            return ($"😮‍💨 {Nombre} no tiene energía suficiente ({Energia}/{EnergiaMaxima}) y realiza un ataque básico.", danioBasico);
        }

        Energia -= CostoEnergiaGolpeDevastador;
        int danioCalculado = (int)Math.Round(AtaqueTotal * 1.8);
        int danioReal = objetivo.RecibirDanio(danioCalculado);
        return ($"⚔️ {Nombre} desata ¡GOLPE DEVASTADOR! sobre {objetivo.Nombre} (Energía: {Energia}/{EnergiaMaxima}).", danioReal);
    }

    protected override void SubirDeNivel()
    {
        base.SubirDeNivel();
        Armadura += 1;
        EnergiaMaxima += 10;
        Energia = EnergiaMaxima;
    }

    internal void RestaurarArmaduraNatural(int armadura)
    {
        Armadura = Math.Max(0, armadura);
    }

    internal void RestaurarEnergia(int energiaMaxima, int energia)
    {
        EnergiaMaxima = Math.Max(1, energiaMaxima);
        Energia = Math.Clamp(energia, 0, EnergiaMaxima);
    }

    public override string ObtenerResumenEstado()
        => $"{base.ObtenerResumenEstado()} | Energía: {Energia}/{EnergiaMaxima} | Armadura: {Armadura}";
}
