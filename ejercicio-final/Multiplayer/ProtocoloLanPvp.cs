using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Multiplayer;

public static class ProtocoloLanPvp
{
    public const int PuertoTcpPorDefecto = 5055;
    public const int PuertoUdpDescubrimiento = 5056;
}

public sealed record AnuncioSalaLan(
    string NombreSala,
    string NombreHost,
    string ClaseHost,
    int NivelHost,
    int PuertoTcp);

public sealed record SalaLanEncontrada(
    string NombreSala,
    string NombreHost,
    string ClaseHost,
    int NivelHost,
    string IpHost,
    int PuertoTcp,
    DateTime UltimoAvisoUtc)
{
    public override string ToString()
        => $"{NombreSala} — {NombreHost} ({ClaseHost} Nv.{NivelHost}) [{IpHost}:{PuertoTcp}]";
}

public sealed record CombatienteEstadoLan(
    string Nombre,
    string ClaseHeroe,
    int Nivel,
    int Vida,
    int VidaMaxima,
    int Mana,
    int ManaMaximo,
    int AtaqueTotal,
    string NombreHabilidadEspecial,
    string ResumenArmadura,
    int PocionesRestantes,
    int Energia = 0,
    int EnergiaMaxima = 0)
{
    public static CombatienteEstadoLan DesdePersonaje(Personaje p)
    {
        int mana = p is Mago m ? m.Mana : 0;
        int manaMax = p is Mago m2 ? m2.ManaMaximo : 0;
        int energia = p is Guerrero g ? g.Energia : 0;
        int energiaMax = p is Guerrero g2 ? g2.EnergiaMaxima : 0;
        string armadura = p.ArmaduraEquipada is not null
            ? $"{p.ArmaduraEquipada.Nombre} (-{p.ArmaduraEquipada.PorcentajeEntero}%)"
            : "Sin armadura";
        int pociones = p.Inventario.Objetos.OfType<Pocion>().Count();

        return new CombatienteEstadoLan(
            p.Nombre,
            p.ClaseHeroe,
            p.Nivel,
            p.Vida,
            p.VidaMaxima,
            mana,
            manaMax,
            p.AtaqueTotal,
            p.NombreHabilidadEspecial,
            armadura,
            pociones,
            energia,
            energiaMax);
    }
}

public sealed record EstadoDueloLan(
    int Turno,
    int IndiceJugadorActivo,
    CombatienteEstadoLan Jugador1,
    CombatienteEstadoLan Jugador2,
    string UltimoEvento,
    int? IndiceGanador,
    int? IndiceAtacante,
    bool EsHabilidad,
    bool FueCuracion);

public sealed record MensajeRedPvp(
    string Tipo,
    HeroeSnapshot? Heroe = null,
    string? Accion = null,
    EstadoDueloLan? Estado = null,
    string? Texto = null);
