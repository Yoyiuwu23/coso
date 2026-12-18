using Microsoft.Data.Sqlite;
using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Items;
using RpgConsola.Models;
using Xunit;

namespace RpgConsola.Tests;

/// <summary>
/// Pruebas unitarias de la base funcional del RPG (deben pasar siempre en verde).
/// </summary>
public class MotorYPersistenciaTests : IDisposable
{
    private readonly string _rutaDbTemporal = Path.Combine(
        Path.GetTempPath(),
        $"rpg_test_{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_rutaDbTemporal))
            File.Delete(_rutaDbTemporal);
    }

    [Fact]
    public void Armadura_ClampeaPorcentajeEntreMinimoYMaximo()
    {
        var muyDebil = new Armadura("Harapos", 0.01);
        var muyFuerte = new Armadura("Égida Divina", 0.99);

        Assert.Equal(Armadura.ReduccionMinima, muyDebil.ReduccionPorcentaje);
        Assert.Equal(Armadura.ReduccionMaxima, muyFuerte.ReduccionPorcentaje);
        Assert.Equal(1, muyFuerte.AplicarReduccion(2));
    }

    [Fact]
    public void Guerrero_MitigaDanioConArmaduraNaturalYArmaduraEquipada()
    {
        var guerrero = new Guerrero("Thorin");
        guerrero.EquiparArmadura(new Armadura("Cota", 0.25, Rareza.Raro, 40));

        // 20 entrante - 4 armadura natural = 16; 25% de reducción sobre 16 = 12
        int danioReal = guerrero.RecibirDanio(20);

        Assert.Equal(12, danioReal);
        Assert.Equal(130 - 12, guerrero.Vida);
    }

    [Fact]
    public void MotorCombate_EjecutaCombateSinConsolaYDerrotaGoblin()
    {
        var guerrero = new Guerrero("Aldric");
        guerrero.EquiparArma(new Arma("Espada Corta", 4));
        var goblin = FabricaEnemigos.CrearParaSala(1); // 45 HP, 10 ATK
        var motor = new MotorCombate();

        // Turno 1: Golpe Devastador (2), Turno 2: Ataque básico (1)
        var acciones = new Queue<string?>(new[] { "2", "1" });
        bool victoria = motor.EjecutarCombate(guerrero, goblin, () => acciones.Dequeue());

        Assert.True(victoria);
        Assert.False(goblin.EstaVivo);
        Assert.Equal(35, guerrero.Experiencia);
        Assert.Equal(50, guerrero.Oro); // 30 inicial + 20 recompensa
    }

    [Fact]
    public void MotorCombate_PermiteHuirSinMatarAlEnemigo()
    {
        var arquero = new Arquero("Lyra");
        var goblin = FabricaEnemigos.CrearParaSala(1);
        var motor = new MotorCombate();

        bool victoria = motor.EjecutarCombate(arquero, goblin, () => "4");

        Assert.False(victoria);
        Assert.True(goblin.EstaVivo);
        Assert.True(arquero.EstaVivo);
    }

    [Fact]
    public void RepositorioPartidas_GuardaCargaYActualizaConInventario()
    {
        var repo = new RepositorioPartidas(_rutaDbTemporal);
        var mago = new Mago("Elara");
        mago.EquiparArma(new Arma("Báculo Rúnico", 9, Rareza.Epico, 60));
        mago.EquiparArmadura(new Armadura("Túnica Arcana", 0.20, Rareza.Raro, 45));
        mago.Inventario.Agregar(new Pocion("Poción Menor", 35, Rareza.Comun, 15));
        mago.Inventario.Agregar(new Armadura("Armadura de Cuero", 0.12, Rareza.Comun, 25));
        mago.RecibirDanio(15);

        long id = repo.GuardarPartida(null, mago, salaActual: 3, enemigosDerrotados: 2);
        PartidaCargada? cargada = repo.CargarPartida(id);

        Assert.NotNull(cargada);
        Assert.Equal("Elara", cargada.Heroe.Nombre);
        Assert.IsType<Mago>(cargada.Heroe);
        Assert.Equal(3, cargada.SalaActual);
        Assert.Equal(2, cargada.EnemigosDerrotados);
        Assert.Equal(mago.Vida, cargada.Heroe.Vida);
        Assert.Equal("Báculo Rúnico", cargada.Heroe.ArmaEquipada?.Nombre);
        Assert.Equal("Túnica Arcana", cargada.Heroe.ArmaduraEquipada?.Nombre);
        Assert.Equal(2, cargada.Heroe.Inventario.Cantidad);

        Assert.True(repo.EliminarPartida(id));
        Assert.Empty(repo.ListarPartidas());
    }

    [Fact]
    public void Personaje_ObtenerBarraExperiencia_MuestraPorcentajeYProgresoCorrecto()
    {
        var guerrero = new Guerrero("Aldric");
        Assert.Equal("[░░░░░░░░░░] 0/50 XP (0%)", guerrero.ObtenerBarraExperiencia(10));

        guerrero.GanarExperiencia(25);
        Assert.Equal("[█████░░░░░] 25/50 XP (50%)", guerrero.ObtenerBarraExperiencia(10));
    }

    [Fact]
    public void Guerrero_HabilidadEspecialConsumeEnergiaYSePersisteEnSqlite()
    {
        var guerrero = new Guerrero("Aldric");
        var enemigo = new Enemigo("Objetivo", 500, 5, 10, 10);

        Assert.Equal(50, guerrero.Energia);
        var (_, d1) = guerrero.UsarHabilidadEspecial(enemigo);
        Assert.Equal(25, guerrero.Energia);
        Assert.True(d1 > guerrero.AtaqueTotal);

        var (_, _) = guerrero.UsarHabilidadEspecial(enemigo);
        Assert.Equal(0, guerrero.Energia);

        // Sin energía suficiente, realiza ataque básico en vez de habilidad
        var (msgSinEnergia, dBasico) = guerrero.UsarHabilidadEspecial(enemigo);
        Assert.Equal(guerrero.AtaqueTotal, dBasico);
        Assert.Contains("energía", msgSinEnergia, StringComparison.OrdinalIgnoreCase);

        guerrero.RegenerarEnergia(8);
        Assert.Equal(8, guerrero.Energia);

        var repo = new RepositorioPartidas(_rutaDbTemporal);
        long id = repo.GuardarPartida(null, guerrero, salaActual: 2, enemigosDerrotados: 1);
        PartidaCargada? cargada = repo.CargarPartida(id);

        Assert.NotNull(cargada);
        var guerreroCargado = Assert.IsType<Guerrero>(cargada.Heroe);
        Assert.Equal(8, guerreroCargado.Energia);
        Assert.Equal(50, guerreroCargado.EnergiaMaxima);
    }

    [Fact]
    public void CreadorHeroePorComando_CreaPaladinYLoPersisteEnSqlite()
    {
        ResultadoComandoHeroe res = CreadorHeroePorComando.CrearDesdeComando("/crear Paladin Uther hp=145 atk=16 cura=25");
        Assert.True(res.Exito);
        Personaje paladin = Assert.IsType<HeroePersonalizado>(res.Heroe);
        Assert.Equal("Uther", paladin.Nombre);
        Assert.Equal("Paladin", paladin.ClaseHeroe);
        Assert.Equal(145, paladin.VidaMaxima);

        paladin.RecibirDanio(40);
        var enemigo = new Enemigo("Goblin", 100, 1, 1, 1);
        var (msg, danio) = paladin.UsarHabilidadEspecial(enemigo);
        Assert.True(danio > 0);
        Assert.True(paladin.Vida > 105); // Sanó +25 HP
        Assert.Contains("sana", msg, StringComparison.OrdinalIgnoreCase);

        var repo = new RepositorioPartidas(_rutaDbTemporal);
        long id = repo.GuardarPartida(null, paladin, salaActual: 2, enemigosDerrotados: 1);
        PartidaCargada? cargada = repo.CargarPartida(id);

        Assert.NotNull(cargada);
        var recargado = Assert.IsType<HeroePersonalizado>(cargada.Heroe);
        Assert.Equal("Paladin", recargado.ClaseHeroe);
        Assert.Equal(25, recargado.CuracionHabilidad);
    }

    [Fact]
    public void CreadorHeroePorComando_SoportaClasesBaseYAyuda()
    {
        ResultadoComandoHeroe magoRes = CreadorHeroePorComando.CrearDesdeComando("/crear Mago Elara");
        Assert.True(magoRes.Exito);
        Assert.IsType<Mago>(magoRes.Heroe);

        ResultadoComandoHeroe ayuda = CreadorHeroePorComando.CrearDesdeComando("/ayuda");
        Assert.False(ayuda.Exito);
        Assert.Contains("/crear Paladin Uther", ayuda.Mensaje);
    }
}
