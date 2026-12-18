using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Models;
using RpgConsola.Multiplayer;

namespace RpgConsola.UI;

/// <summary>
/// Menú y flujo de duelo 1v1 por consola (Local Hot-Seat o LAN WiFi usando héroes guardados en SQLite).
/// </summary>
public static class ArenaPvpConsola
{
    public static void EjecutarMenuPvp(
        RepositorioPartidas repositorio,
        AnimadorConsola animador,
        Func<string?> leerLinea)
    {
        while (true)
        {
            Console.WriteLine("\n⚔️  ARENA 1v1 PvP (SIN RIESGO PARA TU PARTIDA GUARDADA)");
            Console.WriteLine("1) 🏠 Duelo Local (2 héroes en este mismo PC)");
            Console.WriteLine("2) 📡 Crear Sala LAN (Host en tu red WiFi)");
            Console.WriteLine("3) 🔌 Unirse a Sala LAN (buscar en WiFi o ingresar IP)");
            Console.WriteLine("4) ↩️  Volver al menú anterior");
            Console.Write("Elige una opción: ");

            string? opcion = leerLinea();
            if (opcion is null)
                return;

            switch (opcion)
            {
                case "1":
                    EjecutarDueloLocal(repositorio, animador, leerLinea);
                    return;

                case "2":
                    EjecutarHostLanAsync(repositorio, animador, leerLinea).GetAwaiter().GetResult();
                    return;

                case "3":
                    EjecutarClienteLanAsync(repositorio, animador, leerLinea).GetAwaiter().GetResult();
                    return;

                case "4":
                    return;

                default:
                    Console.WriteLine("Opción inválida. Elige entre 1 y 4.");
                    break;
            }
        }
    }

    private static void EjecutarDueloLocal(
        RepositorioPartidas repositorio,
        AnimadorConsola animador,
        Func<string?> leerLinea)
    {
        Personaje? j1 = ElegirHeroeGuardadoParaPvp(repositorio, "Jugador 1", leerLinea);
        if (j1 is null)
            return;

        Personaje? j2 = ElegirHeroeGuardadoParaPvp(repositorio, "Jugador 2", leerLinea);
        if (j2 is null)
            return;

        string claseJ1 = j1.ClaseHeroe;
        string claseJ2 = j2.ClaseHeroe;

        var motor = new MotorPvp();
        motor.MensajeRegistrado += Console.WriteLine;
        motor.DueloIniciado += animador.MostrarEscenaPvp;
        motor.JugadorAtaco += (atacante, defensor, esHab, _) =>
        {
            bool esJ1 = ReferenceEquals(atacante, j1);
            animador.AnimarAtaquePvp(atacante.Nombre, defensor.Nombre, claseJ1, claseJ2, esJ1, esHab);
        };
        motor.JugadorCurado += (heroe, etiqueta) => animador.AnimarCuracion(heroe, etiqueta);
        motor.DueloFinalizado += (ganador, _) =>
        {
            bool ganadorEsJ1 = ReferenceEquals(ganador, j1);
            animador.AnimarVictoriaPvp(ganador.Nombre, claseJ1, claseJ2, ganadorEsJ1);
        };

        motor.EjecutarDueloLocal(j1, j2, (atacante, _, _) =>
        {
            Console.Write($"[{atacante.Nombre}] Elige acción (1-4): ");
            return leerLinea();
        });

        Console.WriteLine("\n🏁 El duelo 1v1 ha terminado. Pulsa [Enter] para continuar...");
        leerLinea();
    }

    private static async Task EjecutarHostLanAsync(
        RepositorioPartidas repositorio,
        AnimadorConsola animador,
        Func<string?> leerLinea)
    {
        Personaje? j1 = ElegirHeroeGuardadoParaPvp(repositorio, "Host (Jugador 1)", leerLinea);
        if (j1 is null)
            return;

        string ipLocal = DescubrimientoLan.ObtenerIpLocalIpv4();
        using var servidor = new ServidorLanPvp(ProtocoloLanPvp.PuertoTcpPorDefecto);

        Console.WriteLine("\n📡 SALA LAN CREADA");
        Console.WriteLine($"   • Tu IP WiFi / LAN : {ipLocal}");
        Console.WriteLine($"   • Puerto TCP       : {servidor.PuertoTcp}");
        Console.WriteLine($"   • Héroe listo      : {j1.Nombre} ({j1.ClaseHeroe} Nv.{j1.Nivel})");
        Console.WriteLine("⏳ Esperando a tu amigo en el mismo WiFi (escribe Ctrl+C para cancelar)...");

        using var cts = new CancellationTokenSource();
        CanalLanPvp canal;
        HeroeSnapshot snapshotCliente;

        try
        {
            var anuncio = new AnuncioSalaLan(
                $"Sala de {j1.Nombre}",
                j1.Nombre,
                j1.ClaseHeroe,
                j1.Nivel,
                servidor.PuertoTcp);

            (canal, snapshotCliente) = await servidor.EsperarRivalAsync(anuncio, cts.Token);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ No se pudo iniciar la sala LAN: {ex.Message}");
            return;
        }

        await using (canal)
        {
            Personaje j2 = snapshotCliente.ReconstruirParaDuelo();
            var motor = new MotorPvp();

            Console.WriteLine($"\n✅ ¡{j2.Nombre} ({j2.ClaseHeroe} Nv.{j2.Nivel}) se conectó al duelo!");
            animador.MostrarEscenaPvp(j1, j2);

            int turno = 1;
            int jugadorActivo = 1;
            var estadoInicial = CrearEstado(turno, jugadorActivo, j1, j2, "¡Comienza el duelo 1v1 LAN!", null, null, false, false);
            await canal.EnviarAsync(new MensajeRedPvp("INICIO", Estado: estadoInicial));

            while (j1.EstaVivo && j2.EstaVivo)
            {
                Personaje atacante = jugadorActivo == 1 ? j1 : j2;
                Personaje defensor = jugadorActivo == 1 ? j2 : j1;

                MostrarEstadoLanConsola(estadoInicial, miIndice: 1);

                string? accion;
                if (jugadorActivo == 1)
                {
                    Console.Write($"[{j1.Nombre}] Tu turno (1:Atacar 2:Habilidad 3:Poción 4:Rendirse): ");
                    accion = leerLinea();
                    if (accion is null)
                        accion = "4";
                }
                else
                {
                    Console.WriteLine($"⏳ Esperando jugada de {j2.Nombre}...");
                    MensajeRedPvp? respuesta;
                    try
                    {
                        respuesta = await canal.RecibirAsync();
                    }
                    catch
                    {
                        respuesta = null;
                    }

                    if (respuesta is null || respuesta.Tipo != "ACCION")
                    {
                        var desconexion = CrearEstado(
                            turno, jugadorActivo, j1, j2,
                            $"🔌 {j2.Nombre} se desconectó. ¡{j1.Nombre} gana el duelo!",
                            indiceGanador: 1, null, false, false);
                        Console.WriteLine($"\n{desconexion.UltimoEvento}");
                        break;
                    }
                    accion = respuesta.Accion;
                }

                ResultadoTurnoPvp res = motor.EjecutarTurno(atacante, defensor, accion);
                if (!res.TurnoConsumido)
                {
                    if (jugadorActivo == 1)
                    {
                        Console.WriteLine(res.Mensaje);
                    }
                    else
                    {
                        var aviso = CrearEstado(turno, jugadorActivo, j1, j2, res.Mensaje, null, null, false, false);
                        await canal.EnviarAsync(new MensajeRedPvp("ESTADO", Estado: aviso));
                    }
                    continue;
                }

                if (res.FueCuracion)
                    animador.AnimarCuracion(atacante, res.Mensaje);
                else if (!res.HuboRendicion)
                    animador.AnimarAtaquePvp(atacante.Nombre, defensor.Nombre, j1.ClaseHeroe, j2.ClaseHeroe, jugadorActivo == 1, res.EsHabilidad);

                int? ganadorIdx = res.Ganador is null
                    ? null
                    : ReferenceEquals(res.Ganador, j1) ? 1 : 2;

                if (ganadorIdx is null)
                {
                    jugadorActivo = jugadorActivo == 1 ? 2 : 1;
                    if (jugadorActivo == 1)
                        turno++;
                }

                estadoInicial = CrearEstado(
                    turno,
                    jugadorActivo,
                    j1,
                    j2,
                    res.Mensaje,
                    ganadorIdx,
                    indiceAtacante: ReferenceEquals(atacante, j1) ? 1 : 2,
                    res.EsHabilidad,
                    res.FueCuracion);

                await canal.EnviarAsync(new MensajeRedPvp(ganadorIdx is not null ? "FIN" : "ESTADO", Estado: estadoInicial));
                Console.WriteLine($"\n{res.Mensaje}");

                if (ganadorIdx is not null)
                {
                    string nombreGanador = ganadorIdx == 1 ? j1.Nombre : j2.Nombre;
                    animador.AnimarVictoriaPvp(nombreGanador, j1.ClaseHeroe, j2.ClaseHeroe, ganadorIdx == 1);
                    break;
                }
            }
        }

        Console.WriteLine("\n🏁 Fin del duelo LAN. Pulsa [Enter] para volver...");
        leerLinea();
    }

    private static async Task EjecutarClienteLanAsync(
        RepositorioPartidas repositorio,
        AnimadorConsola animador,
        Func<string?> leerLinea)
    {
        Console.WriteLine("\n🔍 Buscando salas LAN en tu red WiFi (3 segundos)...");
        IReadOnlyList<SalaLanEncontrada> salas = Array.Empty<SalaLanEncontrada>();
        try
        {
            salas = await DescubrimientoLan.BuscarSalasAsync(TimeSpan.FromSeconds(3), CancellationToken.None);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Aviso al escanear UDP ({ex.Message}). Puedes ingresar la IP manualmente.");
        }

        string ipHost;
        int puerto = ProtocoloLanPvp.PuertoTcpPorDefecto;

        if (salas.Count > 0)
        {
            Console.WriteLine("\n📡 SALAS ENCONTRADAS:");
            for (int i = 0; i < salas.Count; i++)
                Console.WriteLine($"  {i + 1}) {salas[i]}");
            Console.WriteLine("  0) Ingresar IP manualmente");
            Console.Write($"Elige sala (1-{salas.Count} o 0): ");

            if (int.TryParse(leerLinea(), out int sel) && sel >= 1 && sel <= salas.Count)
            {
                ipHost = salas[sel - 1].IpHost;
                puerto = salas[sel - 1].PuertoTcp;
            }
            else
            {
                Console.Write("IP del Host (ej. 192.168.1.40 o 127.0.0.1): ");
                ipHost = (leerLinea() ?? string.Empty).Trim();
            }
        }
        else
        {
            Console.WriteLine("📭 No se detectaron anuncios automáticos (el WiFi puede bloquear broadcast).");
            Console.Write("Ingresa la IP del Host (ej. 192.168.1.40 o 127.0.0.1): ");
            ipHost = (leerLinea() ?? string.Empty).Trim();
        }

        if (string.IsNullOrWhiteSpace(ipHost))
        {
            Console.WriteLine("Cancelado.");
            return;
        }

        Personaje? miHeroe = ElegirHeroeGuardadoParaPvp(repositorio, "Cliente (Jugador 2)", leerLinea);
        if (miHeroe is null)
            return;

        CanalLanPvp canal;
        try
        {
            Console.WriteLine($"🔌 Conectando a {ipHost}:{puerto}...");
            canal = await ClienteLanPvp.ConectarAsync(ipHost, puerto, HeroeSnapshot.DesdePersonaje(miHeroe));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ No se pudo conectar con {ipHost}:{puerto} — {ex.Message}");
            return;
        }

        await using (canal)
        {
            while (true)
            {
                MensajeRedPvp? msg;
                try
                {
                    msg = await canal.RecibirAsync();
                }
                catch
                {
                    msg = null;
                }

                if (msg?.Estado is null)
                {
                    Console.WriteLine("🔌 Se perdió la conexión con el Host.");
                    break;
                }

                EstadoDueloLan estado = msg.Estado;

                if (msg.Tipo == "ESTADO" || msg.Tipo == "FIN")
                {
                    if (estado.IndiceAtacante is int atkIdx && !estado.FueCuracion)
                    {
                        string nomAtk = atkIdx == 1 ? estado.Jugador1.Nombre : estado.Jugador2.Nombre;
                        string nomDef = atkIdx == 1 ? estado.Jugador2.Nombre : estado.Jugador1.Nombre;
                        animador.AnimarAtaquePvp(nomAtk, nomDef, estado.Jugador1.ClaseHeroe, estado.Jugador2.ClaseHeroe, atkIdx == 1, estado.EsHabilidad);
                    }
                    Console.WriteLine($"\n{estado.UltimoEvento}");
                }
                else if (msg.Tipo == "INICIO")
                {
                    Console.WriteLine($"\n✅ ¡Conectado contra {estado.Jugador1.Nombre} ({estado.Jugador1.ClaseHeroe} Nv.{estado.Jugador1.Nivel})!");
                }

                if (estado.IndiceGanador is int ganadorIdx)
                {
                    string nombreGanador = ganadorIdx == 1 ? estado.Jugador1.Nombre : estado.Jugador2.Nombre;
                    animador.AnimarVictoriaPvp(nombreGanador, estado.Jugador1.ClaseHeroe, estado.Jugador2.ClaseHeroe, ganadorIdx == 1);
                    break;
                }

                MostrarEstadoLanConsola(estado, miIndice: 2);

                if (estado.IndiceJugadorActivo == 2)
                {
                    Console.Write($"[{estado.Jugador2.Nombre}] Tu turno (1:Atacar 2:Habilidad 3:Poción 4:Rendirse): ");
                    string? accion = leerLinea() ?? "4";
                    await canal.EnviarAsync(new MensajeRedPvp("ACCION", Accion: accion));
                }
                else
                {
                    Console.WriteLine($"⏳ Esperando jugada de {estado.Jugador1.Nombre}...");
                }
            }
        }

        Console.WriteLine("\n🏁 Fin del duelo LAN. Pulsa [Enter] para volver...");
        leerLinea();
    }

    private static Personaje? ElegirHeroeGuardadoParaPvp(
        RepositorioPartidas repositorio,
        string etiquetaJugador,
        Func<string?> leerLinea)
    {
        IReadOnlyList<ResumenPartida> partidas = repositorio.ListarPartidas();
        if (partidas.Count == 0)
        {
            Console.WriteLine("\n📭 Necesitas tener al menos 1 héroe guardado en SQLite para entrar a 1v1.");
            return null;
        }

        Console.WriteLine($"\n🧙 ELIGE EL HÉROE GUARDADO PARA {etiquetaJugador.ToUpperInvariant()}:");
        for (int i = 0; i < partidas.Count; i++)
        {
            ResumenPartida p = partidas[i];
            Console.WriteLine($"  {i + 1}) {p.NombreHeroe} ({p.ClaseHeroe} Nv.{p.Nivel}) | Sala {p.SalaActual} | Victorias: {p.EnemigosDerrotados}");
        }
        Console.Write($"Selección (1-{partidas.Count}, 0 para cancelar): ");

        if (!int.TryParse(leerLinea(), out int indice) || indice < 1 || indice > partidas.Count)
            return null;

        PartidaCargada? cargada = repositorio.CargarPartida(partidas[indice - 1].Id);
        if (cargada is null)
            return null;

        Personaje clon = HeroeSnapshot.DesdePersonaje(cargada.Heroe).ReconstruirParaDuelo();
        clon.RetosActivos.CopiarDesde(cargada.Heroe.RetosActivos, cargada.Heroe.Inventario, clon.Inventario);
        Console.WriteLine($"✅ Listo para duelo (HP/Maná completos): {clon.ObtenerResumenEstado()}");
        return clon;
    }

    private static EstadoDueloLan CrearEstado(
        int turno,
        int activo,
        Personaje j1,
        Personaje j2,
        string evento,
        int? indiceGanador,
        int? indiceAtacante,
        bool esHabilidad,
        bool fueCuracion)
    {
        return new EstadoDueloLan(
            turno,
            activo,
            CombatienteEstadoLan.DesdePersonaje(j1),
            CombatienteEstadoLan.DesdePersonaje(j2),
            evento,
            indiceGanador,
            indiceAtacante,
            esHabilidad,
            fueCuracion);
    }

    private static void MostrarEstadoLanConsola(EstadoDueloLan estado, int miIndice)
    {
        CombatienteEstadoLan j1 = estado.Jugador1;
        CombatienteEstadoLan j2 = estado.Jugador2;
        string m1 = j1.ManaMaximo > 0 ? $" | Maná: {j1.Mana}/{j1.ManaMaximo}" : j1.EnergiaMaxima > 0 ? $" | Energía: {j1.Energia}/{j1.EnergiaMaxima}" : string.Empty;
        string m2 = j2.ManaMaximo > 0 ? $" | Maná: {j2.Mana}/{j2.ManaMaximo}" : j2.EnergiaMaxima > 0 ? $" | Energía: {j2.Energia}/{j2.EnergiaMaxima}" : string.Empty;

        Console.WriteLine($"\n--- Turno {estado.Turno} | Turno de: {(estado.IndiceJugadorActivo == 1 ? j1.Nombre : j2.Nombre)} ---");
        Console.WriteLine($"J1{(miIndice == 1 ? " (Tú)" : "")}: {j1.Nombre} ({j1.ClaseHeroe} Nv.{j1.Nivel}) [HP: {j1.Vida}/{j1.VidaMaxima}{m1} | ATK: {j1.AtaqueTotal} | {j1.ResumenArmadura} | 🧪 {j1.PocionesRestantes}]");
        Console.WriteLine($"J2{(miIndice == 2 ? " (Tú)" : "")}: {j2.Nombre} ({j2.ClaseHeroe} Nv.{j2.Nivel}) [HP: {j2.Vida}/{j2.VidaMaxima}{m2} | ATK: {j2.AtaqueTotal} | {j2.ResumenArmadura} | 🧪 {j2.PocionesRestantes}]");
        if (estado.IndiceJugadorActivo == miIndice)
        {
            CombatienteEstadoLan mio = miIndice == 1 ? j1 : j2;
            Console.WriteLine($"1) Ataque básico ({mio.AtaqueTotal} ATK)");
            Console.WriteLine($"2) Habilidad especial: {mio.NombreHabilidadEspecial}");
            Console.WriteLine($"3) Usar poción ({mio.PocionesRestantes} disp.)");
            Console.WriteLine("4) Rendirse");
        }
    }
}
