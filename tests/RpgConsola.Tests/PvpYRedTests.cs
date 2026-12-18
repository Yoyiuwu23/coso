using System.Net;
using RpgConsola.Engine;
using RpgConsola.Items;
using RpgConsola.Models;
using RpgConsola.Multiplayer;
using Xunit;

namespace RpgConsola.Tests;

/// <summary>
/// Pruebas unitarias y de red local (loopback TCP) para el sistema de Duelo 1v1 Local y LAN.
/// </summary>
public class PvpYRedTests
{
    [Fact]
    public void HeroeSnapshot_ReconstruirParaDuelo_RestauraVidaYManaCompletosYSinAlterarOriginal()
    {
        var original = new Mago("Elara");
        original.EquiparArma(new Arma("Báculo Rúnico", 10, Rareza.Epico, 75));
        original.EquiparArmadura(new Armadura("Túnica Arcana", 0.25, Rareza.Raro, 45));
        original.Inventario.Agregar(new Pocion("Poción Mayor", 50, Rareza.Raro, 30));
        original.RecibirDanio(40); // Queda herida en campaña

        HeroeSnapshot snapshot = HeroeSnapshot.DesdePersonaje(original);
        Personaje clon = snapshot.ReconstruirParaDuelo();

        Assert.Equal(original.VidaMaxima, clon.Vida);
        Assert.NotEqual(original.Vida, clon.Vida); // El original sigue herido, el clon entra al 100%
        Assert.Equal("Báculo Rúnico", clon.ArmaEquipada?.Nombre);
        Assert.Equal(0.25, clon.ArmaduraEquipada?.ReduccionPorcentaje);
        Assert.Single(clon.Inventario.Objetos.OfType<Pocion>());

        // Dañar al clon hasta 0 en un 1v1 no afecta al personaje guardado original
        clon.RecibirDanio(999);
        Assert.False(clon.EstaVivo);
        Assert.True(original.EstaVivo);
    }

    [Fact]
    public void MotorPvp_DueloTerminaInmediatamenteCuandoUnHeroeLlegaACero()
    {
        var j1 = new Guerrero("Aldric");
        j1.EquiparArma(new Arma("Espada Legendaria", 90));
        var j2 = new Mago("Vex");
        var motor = new MotorPvp();

        // Con Golpe Devastador (2) en turno 1 supera ampliamente la vida del mago
        Personaje? ganador = motor.EjecutarDueloLocal(j1, j2, (_, _, _) => "2");

        Assert.Same(j1, ganador);
        Assert.False(j2.EstaVivo);
        Assert.True(j1.EstaVivo);
    }

    [Fact]
    public void MotorPvp_RendicionTerminaElDueloAFavorDelRival()
    {
        var j1 = new Guerrero("Thorin");
        var j2 = new Arquero("Lyra");
        var motor = new MotorPvp();

        Personaje? ganador = motor.EjecutarDueloLocal(j1, j2, (_, _, _) => "4");

        Assert.Same(j2, ganador);
        Assert.True(j1.EstaVivo);
        Assert.True(j2.EstaVivo);
    }

    [Fact]
    public async Task RedLanPvp_HostYClienteEnLoopbackCompletanDuelo1v1()
    {
        var hostHeroe = new Guerrero("HostAldric");
        hostHeroe.EquiparArma(new Arma("Martillo", 80));

        var clienteHeroe = new Arquero("ClienteRobin");

        using var servidor = new ServidorLanPvp(puertoTcp: 0); // Puerto asignado por el SO
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        Task<(CanalLanPvp Canal, HeroeSnapshot HeroeCliente)> tareaHostEspera =
            servidor.EsperarRivalAsync(anuncioUdp: null, cts.Token);

        await using CanalLanPvp canalCliente = await ClienteLanPvp.ConectarAsync(
            IPAddress.Loopback.ToString(),
            servidor.PuertoTcp,
            HeroeSnapshot.DesdePersonaje(clienteHeroe),
            cts.Token);

        var (canalHost, rivalDto) = await tareaHostEspera;
        await using (canalHost)
        {
            Personaje j2 = rivalDto.ReconstruirParaDuelo();
            var motor = new MotorPvp();

            // Host envía estado inicial y ejecuta ataque 1 (mata al cliente con 80+16=96 o Golpe Devastador "2")
            var inicial = new EstadoDueloLan(
                1, 1,
                CombatienteEstadoLan.DesdePersonaje(hostHeroe),
                CombatienteEstadoLan.DesdePersonaje(j2),
                "Inicio", null, null, false, false);
            await canalHost.EnviarAsync(new MensajeRedPvp("INICIO", Estado: inicial), cts.Token);

            MensajeRedPvp? recibidoInicio = await canalCliente.RecibirAsync(cts.Token);
            Assert.NotNull(recibidoInicio?.Estado);
            Assert.Equal("HostAldric", recibidoInicio.Estado.Jugador1.Nombre);

            ResultadoTurnoPvp res = motor.EjecutarTurno(hostHeroe, j2, "2");
            Assert.Same(hostHeroe, res.Ganador);

            var estadoFin = new EstadoDueloLan(
                1, 1,
                CombatienteEstadoLan.DesdePersonaje(hostHeroe),
                CombatienteEstadoLan.DesdePersonaje(j2),
                res.Mensaje,
                IndiceGanador: 1,
                IndiceAtacante: 1,
                EsHabilidad: true,
                FueCuracion: false);

            await canalHost.EnviarAsync(new MensajeRedPvp("FIN", Estado: estadoFin), cts.Token);
            MensajeRedPvp? recibidoFin = await canalCliente.RecibirAsync(cts.Token);

            Assert.Equal("FIN", recibidoFin?.Tipo);
            Assert.Equal(1, recibidoFin?.Estado?.IndiceGanador);
            Assert.Equal(0, recibidoFin?.Estado?.Jugador2.Vida);
        }
    }
}
