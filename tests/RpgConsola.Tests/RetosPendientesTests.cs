using RpgConsola.Engine;
using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;
using Xunit;

namespace RpgConsola.Tests;

/// <summary>
/// Pruebas de validación para los 6 retos TODO de ejercicio-final.
/// Al principio fallarán en rojo; conforme resuelvas cada reto en ejercicio-final/, pasarán a verde.
/// </summary>
public class RetosPendientesTests
{
    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto1_SubirDeNivel_AumentaStatsYCuraVidaAlMaximo()
    {
        var guerrero = new Guerrero("Aldric");
        int vidaInicial = guerrero.VidaMaxima;
        int atkInicial = guerrero.AtaqueBase;
        guerrero.RecibirDanio(40);

        bool subio = guerrero.GanarExperiencia(50);

        Assert.True(subio);
        Assert.Equal(2, guerrero.Nivel);
        Assert.Equal(vidaInicial + 20, guerrero.VidaMaxima);
        Assert.Equal(atkInicial + 4, guerrero.AtaqueBase);
        Assert.Equal(guerrero.VidaMaxima, guerrero.Vida);
    }

    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto2A_Mago_BolaDeFuegoConsume20ManaYCausaDanioMagico()
    {
        var mago = new Mago("Elara");
        var enemigo = new Enemigo("Objetivo", 200, 5, 10, 10);

        var (mensaje, danio) = mago.UsarHabilidadEspecial(enemigo);

        Assert.Equal(40, mago.Mana); // 60 - 20
        Assert.Equal(mago.AtaqueTotal * 2 + 12, danio);
        Assert.Contains("BOLA DE FUEGO", mensaje, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto2B_Arquero_FlechaPrecisaSuperaAtaqueBasico()
    {
        var arquero = new Arquero("Robin");
        var enemigo = new Enemigo("Objetivo", 200, 5, 10, 10);

        var (_, danio) = arquero.UsarHabilidadEspecial(enemigo);

        int minimoEsperado = (int)Math.Round(arquero.AtaqueTotal * 1.3);
        int maximoEsperado = (int)Math.Round(arquero.AtaqueTotal * 2.5);
        Assert.InRange(danio, minimoEsperado, maximoEsperado);
        Assert.True(danio > arquero.AtaqueTotal);
    }

    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto3_Pocion_CuraAlPersonajeYDevuelveMensajeConHp()
    {
        var guerrero = new Guerrero("Aldric");
        guerrero.RecibirDanio(54); // 54 - 4 armadura = 50 daño real -> HP = 80
        var pocion = new Pocion("Poción Menor", 35);

        string mensaje = pocion.Usar(guerrero);

        Assert.Equal(115, guerrero.Vida);
        Assert.Contains("35", mensaje);
    }

    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto4_Inventario_FiltraPorTipoYSumaValorTotal()
    {
        var inv = new Inventario<Item>(10);
        inv.Agregar(new Arma("Espada", 5, Rareza.Comun, 20));
        inv.Agregar(new Armadura("Escudo", 0.15, Rareza.Raro, 40));
        inv.Agregar(new Pocion("Poción", 30, Rareza.Comun, 15));

        Assert.Single(inv.ObtenerPorTipo<Arma>());
        Assert.Single(inv.ObtenerPorTipo<Armadura>());
        Assert.Single(inv.ObtenerPorTipo<IUsable>());
        Assert.Equal(75, inv.ValorTotal());
    }

    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto5_MotorCombate_DisparaEventoEnemigoDerrotado()
    {
        var guerrero = new Guerrero("Aldric");
        guerrero.EquiparArma(new Arma("Espada Épica", 40));
        var goblin = FabricaEnemigos.CrearParaSala(1);
        var motor = new MotorCombate();

        bool eventoDisparado = false;
        motor.EnemigoDerrotado += (_, _) => eventoDisparado = true;

        bool victoria = motor.EjecutarCombate(guerrero, goblin, () => "1");

        Assert.True(victoria);
        Assert.True(eventoDisparado);
    }

    [Fact]
    [Trait("Categoria", "RetoTODO")]
    public void Reto6_Armadura_MejorarAumentaReduccionConTope75PorCiento()
    {
        var armadura = new Armadura("Cota", 0.20);

        Assert.True(armadura.Mejorar(0.05));
        Assert.Equal(0.25, armadura.ReduccionPorcentaje, precision: 4);

        var casiTope = new Armadura("Placa", 0.72);
        Assert.True(casiTope.Mejorar(0.10));
        Assert.Equal(Armadura.ReduccionMaxima, casiTope.ReduccionPorcentaje);
        Assert.False(casiTope.Mejorar(0.05));
    }
}
