using Microsoft.Data.Sqlite;
using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Models;
using Xunit;

namespace RpgConsola.Tests;

/// <summary>
/// Valida que el catálogo y la compilación en memoria por personaje con Roslyn
/// funcionen de forma aislada en SQLite sin afectar a otros personajes ni al código base.
/// </summary>
public class RetosEnVivoTests : IDisposable
{
    private readonly string _rutaDbTemporal = Path.Combine(
        Path.GetTempPath(),
        $"rpg_retos_pj_{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_rutaDbTemporal))
            File.Delete(_rutaDbTemporal);
    }

    [Fact]
    public void ServicioRetosEnVivo_CatalogoLocalizaYExtraeTodosLosBloquesTodo()
    {
        string? raiz = ServicioRetosEnVivo.EncontrarRaizSolucion();
        Assert.NotNull(raiz);

        IReadOnlyList<DefinicionRetoVivo> catalogo = ServicioRetosEnVivo.ObtenerCatalogo();
        Assert.Equal(8, catalogo.Count);

        foreach (DefinicionRetoVivo reto in catalogo)
        {
            string bloque = ServicioRetosEnVivo.ExtraerBloqueEditable(raiz, reto);
            Assert.False(string.IsNullOrWhiteSpace(bloque));
            Assert.Contains(reto.MarcadorInicio, bloque);
        }
    }

    [Fact]
    public void CompiladorRetosRoslyn_RetosSeGuardanSoloParaElPersonajeActualEnSqlite()
    {
        var repo = new RepositorioPartidas(_rutaDbTemporal);
        var heroeA = new Mago("Elara");
        var heroeB = new Mago("Kael");

        long idA = repo.GuardarPartida(null, heroeA, salaActual: 1, enemigosDerrotados: 0);
        long idB = repo.GuardarPartida(null, heroeB, salaActual: 1, enemigosDerrotados: 0);

        const string codigoReto1 = """
            protected virtual void SubirDeNivel()
            {
                Nivel++;
                VidaMaxima += 20;
                AtaqueBase += 4;
                Vida = VidaMaxima;
            }
            """;

        const string codigoReto2A = """
            public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
            {
                const int costoMana = 20;
                if (Mana < costoMana)
                {
                    int danioBasico = Atacar(objetivo);
                    return ($"💨 {Nombre} sin maná.", danioBasico);
                }
                Mana -= costoMana;
                int danioMagico = AtaqueTotal * 2 + 12;
                int danioReal = objetivo.RecibirDanio(danioMagico);
                return ($"🔥 {Nombre} conjura ¡BOLA DE FUEGO! (Maná: {Mana}/{ManaMaximo})", danioReal);
            }
            """;

        ResultadoValidacionReto r1 = CompiladorRetosRoslyn.CompilarProbarYActivar(heroeA, "Reto1", codigoReto1);
        ResultadoValidacionReto r2 = CompiladorRetosRoslyn.CompilarProbarYActivar(heroeA, "Reto2A", codigoReto2A);
        Assert.True(r1.Compilo && r1.TestSuperado);
        Assert.True(r2.Compilo && r2.TestSuperado);

        repo.GuardarRetoPersonaje(idA, "Reto1", codigoReto1, completado: true);
        repo.GuardarRetoPersonaje(idA, "Reto2A", codigoReto2A, completado: true);

        // Recargar ambos héroes desde SQLite: Elara (A) tiene sus retos; Kael (B) sigue en 0
        PartidaCargada? cargadaA = repo.CargarPartida(idA);
        PartidaCargada? cargadaB = repo.CargarPartida(idB);

        Assert.NotNull(cargadaA);
        Assert.NotNull(cargadaB);
        Assert.Contains("Reto1", cargadaA.Heroe.RetosActivos.RetosActivosIds);
        Assert.Contains("Reto2A", cargadaA.Heroe.RetosActivos.RetosActivosIds);
        Assert.Empty(cargadaB.Heroe.RetosActivos.RetosActivosIds);

        // Verificar en ejecución real: A sube stats y lanza Bola de Fuego; B sigue con stub TODO
        Assert.True(cargadaA.Heroe.GanarExperiencia(50));
        Assert.Equal(2, cargadaA.Heroe.Nivel);
        Assert.Equal(110, cargadaA.Heroe.VidaMaxima); // 90 + 20

        var objetivoA = new Enemigo("GoblinA", 200, 1, 1, 1);
        var (_, danioA) = cargadaA.Heroe.UsarHabilidadEspecial(objetivoA);
        Assert.Equal(cargadaA.Heroe.AtaqueTotal * 2 + 12, danioA);

        var objetivoB = new Enemigo("GoblinB", 200, 1, 1, 1);
        var (msgB, _) = cargadaB.Heroe.UsarHabilidadEspecial(objetivoB);
        Assert.Contains("TODO Reto 2A", msgB);
    }

    [Fact]
    public void CompiladorRetosRoslyn_CodigoConErrorNoSeActivaEnElPersonaje()
    {
        var guerrero = new Guerrero("Aldric");
        ResultadoValidacionReto res = CompiladorRetosRoslyn.CompilarProbarYActivar(
            guerrero,
            "Reto1",
            "protected virtual void SubirDeNivel() { esto_no_compila; }");

        Assert.False(res.Compilo);
        Assert.False(res.TestSuperado);
        Assert.Empty(guerrero.RetosActivos.RetosActivosIds);
    }
}
