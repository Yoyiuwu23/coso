using RpgConsola.Audio;
using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;
using RpgConsola.UI;

namespace RpgConsola;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string? rutaDbExplicita = ObtenerValorArg(args, "--db");
        string rutaDb = rutaDbExplicita ?? RepositorioPartidas.ObtenerRutaDbPorDefecto();
        long? partidaDirectaId = long.TryParse(ObtenerValorArg(args, "--partida"), out long pid) ? pid : null;
        var animador = new AnimadorConsola();
        var repositorio = new RepositorioPartidas(rutaDb);
        using var musica = new ReproductorMusica8Bits();
        if (!Console.IsOutputRedirected)
            musica.IniciarBucle();

        MostrarBanner();
        PartidaCargada? sesion;
        if (partidaDirectaId is long idDirecto)
        {
            sesion = repositorio.CargarPartida(idDirecto);
            if (sesion is not null)
                Console.WriteLine($"\n🔄 ¡Juego reiniciado en vivo! Continuando con {sesion.Heroe.Nombre} en Sala {sesion.SalaActual}.");
            else
                sesion = MenuInicio(repositorio, animador);
        }
        else
        {
            animador.MostrarIntroAnimada();
            sesion = MenuInicio(repositorio, animador);
        }

        if (sesion is null)
        {
            Console.WriteLine("\n👋 ¡Hasta la próxima!");
            return;
        }

        long partidaId = sesion.Id;
        Personaje heroe = sesion.Heroe;
        int salaActual = sesion.SalaActual;
        int enemigosDerrotados = sesion.EnemigosDerrotados;

        var motor = new MotorCombate();

        // Suscripción a eventos del motor (Nivel 6 y Nivel 8)
        motor.MensajeRegistrado += Console.WriteLine;
        motor.CombateIniciado += animador.MostrarEscenaCombate;
        motor.HeroeAtaco += animador.AnimarAtaqueHeroe;
        motor.EnemigoAtaco += animador.AnimarAtaqueEnemigo;
        motor.HeroeCurado += animador.AnimarCuracion;
        motor.RepetirAnimacionSolicitada += animador.RepetirUltimaAnimacion;
        motor.EnemigoDerrotado += (h, e) =>
        {
            enemigosDerrotados++;
            if (enemigosDerrotados == 1)
                Console.WriteLine($"🏆 [LOGRO DESBLOQUEADO] Primera Sangre: {h.Nombre} venció a {e.Nombre}.");
            else if (enemigosDerrotados == 3)
                Console.WriteLine("🏆 [LOGRO DESBLOQUEADO] Veterano de la Mazmorra (3 victorias).");

            if (e.Nombre.Contains("Dragón"))
                Console.WriteLine($"🏆 [LOGRO DESBLOQUEADO] Matadragones: ¡{h.Nombre} es una leyenda!");
        };

        bool jugando = true;

        while (jugando && heroe.EstaVivo)
        {
            Console.WriteLine("\n============================================================");
            Console.WriteLine($"🏰 SALA ACTUAL: {salaActual} | Victorias registradas: {enemigosDerrotados}");
            Console.WriteLine($"🧙 {heroe.ObtenerResumenEstado()}");
            Console.WriteLine($"✨ EXP: {heroe.ObtenerBarraExperiencia()}");
            Console.WriteLine("============================================================");
            Console.WriteLine("1) ⚔️  Explorar sala y combatir");
            Console.WriteLine("2) 🎒 Abrir inventario (ver / usar / equipar)");
            Console.WriteLine("3) 🏪 Visitar la tienda del mercader");
            Console.WriteLine("4) 🏕️  Descansar en la hoguera (10 oro)");
            Console.WriteLine($"5) 🎞️  Animaciones gráficas: {(animador.Habilitado ? "ACTIVADAS" : "DESACTIVADAS")}");
            if (animador.Habilitado && animador.TieneUltimaAnimacion)
                Console.WriteLine("R) 🔁 Repetir última animación");
            Console.WriteLine($"M) 🔊 Música 8-bit: {(musica.EstaReproduciendo ? "ACTIVADA" : "DESACTIVADA")} (Vol: {musica.NivelVolumen}/10)  |  V) 🎚️ Cambiar volumen (1-10)");
            Console.WriteLine("6) 🧩 Taller de Retos en Vivo (editar, probar y reiniciar)");
            Console.WriteLine("7) 💾 Guardar y salir");
            Console.Write("Selecciona una opción: ");

            string? opcion = LeerLinea();
            if (opcion is null)
                break;

            switch (opcion.ToUpperInvariant())
            {
                case "1":
                    Enemigo enemigo = FabricaEnemigos.CrearParaSala(salaActual);
                    bool victoria = motor.EjecutarCombate(heroe, enemigo, () =>
                    {
                        Console.Write("Elige tu acción: ");
                        return LeerLinea();
                    });
                    if (victoria)
                    {
                        animador.AnimarVictoria(heroe, enemigo);
                        Item botin = FabricaEnemigos.GenerarBotin(salaActual);
                        if (heroe.Inventario.Agregar(botin))
                            Console.WriteLine($"🎁 Has encontrado un botín: {botin}");
                        else
                            Console.WriteLine($"⚠️ Tu inventario está lleno. Dejas atrás: {botin}");

                        salaActual++;
                    }
                    if (heroe.EstaVivo)
                        repositorio.GuardarPartida(partidaId, heroe, salaActual, enemigosDerrotados);
                    break;

                case "2":
                    GestionarInventario(heroe);
                    repositorio.GuardarPartida(partidaId, heroe, salaActual, enemigosDerrotados);
                    break;

                case "3":
                    VisitarTienda(heroe);
                    repositorio.GuardarPartida(partidaId, heroe, salaActual, enemigosDerrotados);
                    break;

                case "4":
                    Descansar(heroe, animador);
                    repositorio.GuardarPartida(partidaId, heroe, salaActual, enemigosDerrotados);
                    break;

                case "5":
                    animador.Habilitado = !animador.Habilitado;
                    Console.WriteLine($"🎞️ Animaciones en consola {(animador.Habilitado ? "activadas" : "desactivadas")}.");
                    break;

                case "R":
                    animador.RepetirUltimaAnimacion();
                    break;

                case "M":
                    bool sonando = musica.Alternar();
                    Console.WriteLine($"🔊 Música 8-bit {(sonando ? "activada" : "silenciada")}.");
                    break;

                case "V":
                    Console.Write("🎚️ Nuevo volumen de música (1 a 10): ");
                    if (int.TryParse(LeerLinea(), out int nuevoVol) && nuevoVol >= 1 && nuevoVol <= 10)
                    {
                        musica.EstablecerVolumen(nuevoVol);
                        Console.WriteLine($"🔊 Volumen ajustado a {musica.NivelVolumen}/10.");
                    }
                    else
                    {
                        Console.WriteLine("Ingresa un número entero entre 1 y 10.");
                    }
                    break;

                case "6":
                    string? raiz = ServicioRetosEnVivo.EncontrarRaizSolucion();
                    TallerRetosConsola.Ejecutar(repositorio, partidaId, heroe, raiz, LeerLinea);
                    repositorio.GuardarPartida(partidaId, heroe, salaActual, enemigosDerrotados);
                    break;

                case "7":
                    repositorio.GuardarPartida(partidaId, heroe, salaActual, enemigosDerrotados);
                    jugando = false;
                    Console.WriteLine("\n💾 Partida guardada en SQLite.");
                    Console.WriteLine("👋 ¡Gracias por jugar a Las Crónicas de C#!");
                    break;

                default:
                    Console.WriteLine("Opción no reconocida. Intenta del 1 al 7.");
                    break;
            }
        }

        if (!heroe.EstaVivo)
        {
            Console.WriteLine($"\n📜 Fin de la partida. {heroe.Nombre} llegó hasta la Sala {salaActual} con {enemigosDerrotados} victorias.");
            Console.WriteLine("💡 Tu último punto guardado antes del combate sigue disponible si eliges 'Continuar'.");
        }
    }

    private static PartidaCargada? MenuInicio(RepositorioPartidas repositorio, AnimadorConsola animador)
    {
        while (true)
        {
            IReadOnlyList<ResumenPartida> partidas = repositorio.ListarPartidas();
            if (partidas.Count == 0)
            {
                Console.WriteLine("\n📭 No hay partidas guardadas. ¡Comencemos una nueva aventura!");
                return CrearYGuardarNuevaPartida(repositorio);
            }

            Console.WriteLine("\n📜 MENÚ DE INICIO");
            Console.WriteLine("1) ▶️  Continuar partida guardada");
            Console.WriteLine("2) 🆕 Nueva partida");
            Console.WriteLine("3) ⚔️  Duelo 1v1 PvP (Local o LAN WiFi)");
            Console.WriteLine("4) 🗑️  Eliminar una partida guardada");
            Console.WriteLine("5) 🚪 Salir");
            Console.Write("Elige una opción: ");

            string? opcion = LeerLinea();
            if (opcion is null)
                return null;

            switch (opcion)
            {
                case "1":
                    PartidaCargada? cargada = SeleccionarPartida(repositorio, partidas);
                    if (cargada is not null)
                        return cargada;
                    break;

                case "2":
                    return CrearYGuardarNuevaPartida(repositorio);

                case "3":
                    ArenaPvpConsola.EjecutarMenuPvp(repositorio, animador, LeerLinea);
                    break;

                case "4":
                    EliminarPartidaGuardada(repositorio, partidas);
                    break;

                case "5":
                    return null;

                default:
                    Console.WriteLine("Opción inválida. Elige entre 1 y 5.");
                    break;
            }
        }
    }

    private static PartidaCargada? CrearYGuardarNuevaPartida(RepositorioPartidas repositorio)
    {
        Personaje? nuevoHeroe = CrearHeroe();
        if (nuevoHeroe is null)
            return null;

        CreadorHeroePorComando.EquiparEquipoInicial(nuevoHeroe);
        long nuevoId = repositorio.GuardarPartida(null, nuevoHeroe, salaActual: 1, enemigosDerrotados: 0);
        return new PartidaCargada(nuevoId, nuevoHeroe, SalaActual: 1, EnemigosDerrotados: 0);
    }

    private static PartidaCargada? SeleccionarPartida(RepositorioPartidas repositorio, IReadOnlyList<ResumenPartida> partidas)
    {
        Console.WriteLine("\n💾 PARTIDAS GUARDADAS:");
        for (int i = 0; i < partidas.Count; i++)
        {
            ResumenPartida p = partidas[i];
            Console.WriteLine($"  {i + 1}) {p.NombreHeroe} ({p.ClaseHeroe} Nv.{p.Nivel}) | Sala {p.SalaActual} | Victorias: {p.EnemigosDerrotados} | {p.ActualizadoEn}");
        }

        Console.Write(partidas.Count == 1
            ? "Presiona [Enter] o [1] para cargar (0 para volver): "
            : $"Elige partida (1-{partidas.Count}, 0 para volver): ");

        string? entrada = LeerLinea();
        if (string.IsNullOrEmpty(entrada) && partidas.Count == 1)
            entrada = "1";

        if (!int.TryParse(entrada, out int indice) || indice < 0 || indice > partidas.Count)
        {
            Console.WriteLine("Selección inválida.");
            return null;
        }

        if (indice == 0)
            return null;

        PartidaCargada? cargada = repositorio.CargarPartida(partidas[indice - 1].Id);
        if (cargada is not null)
            Console.WriteLine($"\n✅ Partida cargada: {cargada.Heroe.ObtenerResumenEstado()}");

        return cargada;
    }

    private static void EliminarPartidaGuardada(RepositorioPartidas repositorio, IReadOnlyList<ResumenPartida> partidas)
    {
        Console.WriteLine("\n🗑️ ELIMINAR PARTIDA:");
        for (int i = 0; i < partidas.Count; i++)
        {
            ResumenPartida p = partidas[i];
            Console.WriteLine($"  {i + 1}) {p.NombreHeroe} ({p.ClaseHeroe} Nv.{p.Nivel}) | Sala {p.SalaActual} | {p.ActualizadoEn}");
        }
        Console.Write($"Número a eliminar (1-{partidas.Count}, 0 para cancelar): ");

        if (int.TryParse(LeerLinea(), out int indice) && indice >= 1 && indice <= partidas.Count)
        {
            ResumenPartida seleccionada = partidas[indice - 1];
            if (repositorio.EliminarPartida(seleccionada.Id))
                Console.WriteLine($"🗑️ Partida de '{seleccionada.NombreHeroe}' eliminada.");
        }
    }

    private static string? ObtenerValorArg(string[] args, string bandera)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], bandera, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(args[i + 1]))
            {
                return args[i + 1];
            }
        }
        return null;
    }

    private static string? LeerLinea()
        => Console.ReadLine()?.Trim('\uFEFF', ' ', '\t', '\r', '\n');

    private static void MostrarBanner()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║        ⚔️  LAS CRÓNICAS DE C# — RPG DE POO  ⚔️        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
    }

    private static Personaje? CrearHeroe()
    {
        Console.Write("\nIngresa el nombre de tu héroe: ");
        string? nombre = LeerLinea();
        if (nombre is null)
            return null;
        if (string.IsNullOrWhiteSpace(nombre))
            nombre = "Aventurero";

        while (true)
        {
            Console.WriteLine("\nElige tu clase (o escribe un comando directo como '/crear Paladin Uther'):");
            Console.WriteLine("1) 🛡️ Guerrero — Alta vida, 50 Energía, armadura y Golpe Devastador");
            Console.WriteLine("2) 🔥 Mago     — Alto daño mágico con Maná (Incluye TODO Reto 2A)");
            Console.WriteLine("3) 🏹 Arquero  — Ataques precisos con probabilidad crítica (Incluye TODO Reto 2B)");
            Console.WriteLine("4) ⌨️ Crear por comando (ej. Paladín u otra clase personalizada)");
            Console.Write("Clase (1-4 o comando): ");

            string? eleccion = LeerLinea();
            if (eleccion is null)
                return null;

            if (eleccion.StartsWith('/') || eleccion.StartsWith("crear ", StringComparison.OrdinalIgnoreCase))
            {
                ResultadoComandoHeroe resDirecto = CreadorHeroePorComando.CrearDesdeComando(eleccion);
                Console.WriteLine(resDirecto.Mensaje);
                if (resDirecto.Exito && resDirecto.Heroe is not null)
                    return resDirecto.Heroe;
                continue;
            }

            switch (eleccion)
            {
                case "1": return new Guerrero(nombre);
                case "2": return new Mago(nombre);
                case "3": return new Arquero(nombre);
                case "4":
                    Console.WriteLine(CreadorHeroePorComando.ObtenerAyudaComandos());
                    Console.Write("Comando: ");
                    ResultadoComandoHeroe resCmd = CreadorHeroePorComando.CrearDesdeComando(LeerLinea());
                    Console.WriteLine(resCmd.Mensaje);
                    if (resCmd.Exito && resCmd.Heroe is not null)
                        return resCmd.Heroe;
                    break;
                default:
                    Console.WriteLine("Por favor, elige 1-4 o escribe un comando '/crear ...'.");
                    break;
            }
        }
    }

    private static void GestionarInventario(Personaje heroe)
    {
        Console.WriteLine($"\n🎒 INVENTARIO ({heroe.Inventario.Cantidad}/{heroe.Inventario.CapacidadMaxima}) | Valor total: {heroe.Inventario.ValorTotal()} oro");

        if (heroe.Inventario.Cantidad == 0)
        {
            Console.WriteLine("  (Vacío)");
            return;
        }

        for (int i = 0; i < heroe.Inventario.Objetos.Count; i++)
        {
            Console.WriteLine($"  {i + 1}) {heroe.Inventario.Objetos[i]}");
        }

        Console.WriteLine("\nAcciones: [E] Equipar mejor arma | [A] Equipar mejor armadura | [U] Usar poción | [1-N] Elegir ítem | [Enter] Volver");
        Console.Write("Opción: ");
        string? accion = LeerLinea()?.ToUpperInvariant();

        if (int.TryParse(accion, out int indiceItem) && indiceItem >= 1 && indiceItem <= heroe.Inventario.Objetos.Count)
        {
            Item seleccionado = heroe.Inventario.Objetos[indiceItem - 1];
            switch (seleccionado)
            {
                case Arma armaElegida:
                    heroe.Inventario.Quitar(armaElegida);
                    if (heroe.ArmaEquipada is not null)
                        heroe.Inventario.Agregar(heroe.ArmaEquipada);
                    heroe.EquiparArma(armaElegida);
                    Console.WriteLine($"🗡️ Equipaste: {armaElegida}");
                    break;

                case Armadura armaduraElegida:
                    heroe.Inventario.Quitar(armaduraElegida);
                    if (heroe.ArmaduraEquipada is not null)
                        heroe.Inventario.Agregar(heroe.ArmaduraEquipada);
                    heroe.EquiparArmadura(armaduraElegida);
                    Console.WriteLine($"🛡️ Equipaste: {armaduraElegida}");
                    break;

                case IUsable usableElegido:
                    Console.WriteLine(usableElegido.Usar(heroe));
                    heroe.Inventario.Quitar(seleccionado);
                    break;
            }
            return;
        }

        if (accion == "E")
        {
            Arma? mejorArma = heroe.Inventario.Objetos
                .OfType<Arma>()
                .OrderByDescending(a => a.DanioExtra)
                .FirstOrDefault();

            if (mejorArma is null)
            {
                Console.WriteLine("No tienes armas guardadas en el inventario.");
                return;
            }

            heroe.Inventario.Quitar(mejorArma);
            if (heroe.ArmaEquipada is not null)
                heroe.Inventario.Agregar(heroe.ArmaEquipada);

            heroe.EquiparArma(mejorArma);
            Console.WriteLine($"🗡️ Equipaste: {mejorArma}");
        }
        else if (accion == "A")
        {
            Armadura? mejorArmadura = heroe.Inventario.Objetos
                .OfType<Armadura>()
                .OrderByDescending(a => a.ReduccionPorcentaje)
                .FirstOrDefault();

            if (mejorArmadura is null)
            {
                Console.WriteLine("No tienes armaduras guardadas en el inventario.");
                return;
            }

            heroe.Inventario.Quitar(mejorArmadura);
            if (heroe.ArmaduraEquipada is not null)
                heroe.Inventario.Agregar(heroe.ArmaduraEquipada);

            heroe.EquiparArmadura(mejorArmadura);
            Console.WriteLine($"🛡️ Equipaste: {mejorArmadura}");
        }
        else if (accion == "U")
        {
            IUsable? usable = heroe.Inventario.ObtenerPorTipo<IUsable>().FirstOrDefault();
            if (usable is null)
            {
                Console.WriteLine("No se encontraron objetos usables. (Si ves pociones arriba, completa el TODO Reto 4A en Inventario.cs).");
                return;
            }

            Console.WriteLine(usable.Usar(heroe));
            if (usable is Item item)
                heroe.Inventario.Quitar(item);
        }
    }

    private static void VisitarTienda(Personaje heroe)
    {
        Console.WriteLine("\n🏪 TIENDA DEL MERCADER (Tu oro: " + heroe.Oro + ")");
        Console.WriteLine("1) Poción Menor (+35 HP)                — 15 oro");
        Console.WriteLine("2) Poción Mayor (+70 HP)                — 35 oro");
        Console.WriteLine("3) Espada Rúnica (+12 ATK, Épico)       — 55 oro");
        Console.WriteLine("4) Cota de Malla (-20% daño, Raro)      — 40 oro");
        Console.WriteLine("5) Placa del Guardián (-35% daño, Épico)— 80 oro");
        Console.WriteLine("6) Forjar armadura equipada (+5% red.)  — 30 oro (Reto 6)");
        Console.WriteLine("7) 💰 Vender objetos del inventario (60% de su valor)");
        Console.WriteLine("8) Salir de la tienda");
        Console.Write("¿Qué deseas hacer?: ");

        string? opcion = LeerLinea();
        if (opcion == "6")
        {
            ForjarArmaduraEquipada(heroe);
            return;
        }
        if (opcion == "7")
        {
            VenderObjetos(heroe);
            return;
        }

        Item? compra = opcion switch
        {
            "1" => new Pocion("Poción Menor", 35, Rareza.Comun, 15),
            "2" => new Pocion("Poción Mayor", 70, Rareza.Raro, 35),
            "3" => new Arma("Espada Rúnica", 12, Rareza.Epico, 55),
            "4" => new Armadura("Cota de Malla", 0.20, Rareza.Raro, 40),
            "5" => new Armadura("Placa del Guardián", 0.35, Rareza.Epico, 80),
            _ => null
        };

        if (compra is null) return;

        if (!heroe.GastarOro(compra.Precio))
        {
            Console.WriteLine("❌ No tienes oro suficiente.");
            return;
        }

        if (!heroe.Inventario.Agregar(compra))
        {
            heroe.GanarOro(compra.Precio); // Reembolso seguro
            Console.WriteLine("❌ Tu inventario está lleno. Compra cancelada.");
            return;
        }

        Console.WriteLine($"✅ Compraste {compra} y se guardó en tu inventario.");
    }

    private static void VenderObjetos(Personaje heroe)
    {
        while (true)
        {
            if (heroe.Inventario.Cantidad == 0)
            {
                Console.WriteLine("🎒 No tienes objetos en el inventario para vender.");
                return;
            }

            Console.WriteLine($"\n💰 VENDER OBJETOS (Tu oro: {heroe.Oro})");
            for (int i = 0; i < heroe.Inventario.Objetos.Count; i++)
            {
                Item item = heroe.Inventario.Objetos[i];
                int precioVenta = CalcularPrecioVenta(item);
                Console.WriteLine($"  {i + 1}) {item} — Venta: {precioVenta} oro");
            }
            Console.Write($"Elige objeto a vender (1-{heroe.Inventario.Objetos.Count}, 0 o Enter para volver): ");

            string? entrada = LeerLinea();
            if (string.IsNullOrEmpty(entrada) || entrada == "0")
                return;

            if (!int.TryParse(entrada, out int indice) || indice < 1 || indice > heroe.Inventario.Objetos.Count)
            {
                Console.WriteLine("Selección inválida.");
                continue;
            }

            Item elegido = heroe.Inventario.Objetos[indice - 1];
            int ganancia = CalcularPrecioVenta(elegido);
            heroe.Inventario.Quitar(elegido);
            heroe.GanarOro(ganancia);
            Console.WriteLine($"💰 Vendiste '{elegido.Nombre}' por {ganancia} oro. (Oro actual: {heroe.Oro})");
        }
    }

    private static int CalcularPrecioVenta(Item item)
        => Math.Max(1, (int)Math.Round(item.Precio * 0.6));

    private static void ForjarArmaduraEquipada(Personaje heroe)
    {
        const int costoForja = 30;
        if (heroe.ArmaduraEquipada is null)
        {
            Console.WriteLine("❌ No tienes ninguna armadura equipada para forjar.");
            return;
        }

        if (!heroe.GastarOro(costoForja))
        {
            Console.WriteLine($"❌ Necesitas {costoForja} de oro para mejorar tu armadura.");
            return;
        }

        if (heroe.MejorarArmaduraEquipada(0.05))
        {
            Console.WriteLine($"🔨 ¡Forja exitosa! {heroe.ArmaduraEquipada}");
        }
        else
        {
            heroe.GanarOro(costoForja);
            Console.WriteLine("⚠️ No se pudo mejorar la armadura (ya está al máximo 75% o falta completar el TODO Reto 6 en Items/Armadura.cs).");
        }
    }

    private static void Descansar(Personaje heroe, AnimadorConsola animador)
    {
        const int costoDescanso = 10;
        if (!heroe.GastarOro(costoDescanso))
        {
            Console.WriteLine($"❌ Necesitas {costoDescanso} de oro para descansar en la hoguera.");
            return;
        }

        int curado = heroe.Curar(heroe.VidaMaxima / 2);
        animador.AnimarCuracion(heroe, "Hoguera de Descanso");
        Console.WriteLine($"🏕️ Descansas junto al fuego y recuperas {curado} HP.");

        if (heroe is Mago mago)
        {
            mago.RegenerarMana(mago.ManaMaximo);
            Console.WriteLine($"✨ Tu maná se restauró por completo ({mago.Mana}/{mago.ManaMaximo}).");
        }
        else if (heroe is Guerrero guerrero)
        {
            guerrero.RegenerarEnergia(guerrero.EnergiaMaxima);
            Console.WriteLine($"⚡ Tu energía se restauró por completo ({guerrero.Energia}/{guerrero.EnergiaMaxima}).");
        }
    }
}
