using RpgConsola.Engine;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Multiplayer;

public sealed record ArmaSnapshot(string Nombre, int DanioExtra, Rareza Rareza, int Precio);

public sealed record ArmaduraSnapshot(string Nombre, double ReduccionPorcentaje, Rareza Rareza, int Precio);

public sealed record PocionSnapshot(string Nombre, int PuntosCuracion, Rareza Rareza, int Precio);

/// <summary>
/// Instantánea serializable de un héroe guardado para clonarlo en duelos PvP (Local o LAN)
/// sin alterar su partida original en SQLite.
/// </summary>
public sealed record HeroeSnapshot(
    string Nombre,
    string ClaseHeroe,
    int Nivel,
    int VidaMaxima,
    int AtaqueBase,
    int ManaMaximo,
    int ArmaduraNatural,
    ArmaSnapshot? Arma,
    ArmaduraSnapshot? Armadura,
    IReadOnlyList<PocionSnapshot> Pociones,
    int EnergiaMaxima = 0,
    string? HabilidadNombre = null,
    double HabilidadMultiplicador = 1.4,
    int HabilidadCuracion = 0)
{
    public static HeroeSnapshot DesdePersonaje(Personaje heroe)
    {
        ArmaSnapshot? arma = heroe.ArmaEquipada is not null
            ? new ArmaSnapshot(
                heroe.ArmaEquipada.Nombre,
                heroe.ArmaEquipada.DanioExtra,
                heroe.ArmaEquipada.Rareza,
                heroe.ArmaEquipada.Precio)
            : null;

        ArmaduraSnapshot? armadura = heroe.ArmaduraEquipada is not null
            ? new ArmaduraSnapshot(
                heroe.ArmaduraEquipada.Nombre,
                heroe.ArmaduraEquipada.ReduccionPorcentaje,
                heroe.ArmaduraEquipada.Rareza,
                heroe.ArmaduraEquipada.Precio)
            : null;

        var pociones = heroe.Inventario.Objetos
            .OfType<Pocion>()
            .Select(p => new PocionSnapshot(p.Nombre, p.PuntosCuracion, p.Rareza, p.Precio))
            .ToList();

        int manaMax = heroe is Mago mago ? mago.ManaMaximo : 0;
        int armNatural = heroe is Guerrero guerrero ? guerrero.Armadura : 0;
        int energiaMax = heroe is Guerrero guerreroEner ? guerreroEner.EnergiaMaxima : 0;
        string? habNombre = heroe is HeroePersonalizado hp1 ? hp1.NombreHabilidadEspecial : null;
        double habMult = heroe is HeroePersonalizado hp2 ? hp2.MultiplicadorHabilidad : 1.4;
        int habCura = heroe is HeroePersonalizado hp3 ? hp3.CuracionHabilidad : 0;

        return new HeroeSnapshot(
            heroe.Nombre,
            heroe.ClaseHeroe,
            heroe.Nivel,
            heroe.VidaMaxima,
            heroe.AtaqueBase,
            manaMax,
            armNatural,
            arma,
            armadura,
            pociones,
            energiaMax,
            habNombre,
            habMult,
            habCura);
    }

    /// <summary>
    /// Crea un clon listo para duelo 1v1 con vida y maná al máximo, conservando nivel y equipo.
    /// </summary>
    public Personaje ReconstruirParaDuelo()
    {
        Personaje clon = ClaseHeroe switch
        {
            "Mago" => new Mago(Nombre),
            "Arquero" => new Arquero(Nombre),
            "Guerrero" => new Guerrero(Nombre),
            _ => CreadorHeroePorComando.InstanciarSubclaseSiExiste(ClaseHeroe, Nombre)
                 ?? new HeroePersonalizado(Nombre, ClaseHeroe, VidaMaxima, AtaqueBase, HabilidadNombre, HabilidadMultiplicador, HabilidadCuracion)
        };

        int vidaMaxSegura = Math.Max(1, VidaMaxima);
        clon.RestaurarProgreso(Nivel, experiencia: 0, vidaMaxSegura, vidaMaxSegura, AtaqueBase, oro: 0);

        if (clon is Guerrero guerrero)
        {
            guerrero.RestaurarArmaduraNatural(ArmaduraNatural);
            int eMax = EnergiaMaxima > 0 ? EnergiaMaxima : 50;
            guerrero.RestaurarEnergia(eMax, eMax);
        }
        else if (clon is Mago mago)
        {
            mago.RestaurarMana(Math.Max(1, ManaMaximo), Math.Max(1, ManaMaximo));
        }

        if (Arma is not null)
            clon.EquiparArma(new Arma(Arma.Nombre, Arma.DanioExtra, Arma.Rareza, Arma.Precio));

        if (Armadura is not null)
            clon.EquiparArmadura(new Armadura(Armadura.Nombre, Armadura.ReduccionPorcentaje, Armadura.Rareza, Armadura.Precio));

        foreach (PocionSnapshot p in Pociones)
            clon.Inventario.Agregar(new Pocion(p.Nombre, p.PuntosCuracion, p.Rareza, p.Precio));

        return clon;
    }
}
