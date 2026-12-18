using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Engine;

/// <summary>
/// Motor de combate por turnos desacoplado mediante eventos (Niveles 6 y 7).
/// </summary>
public class MotorCombate
{
    public event Action<string>? MensajeRegistrado;
    public event Action<Personaje, Enemigo>? EnemigoDerrotado;
    public event Action<Personaje, Enemigo>? CombateIniciado;
    public event Action<Personaje, Enemigo, bool>? HeroeAtaco;
    public event Action<Personaje, Enemigo>? EnemigoAtaco;
    public event Action<Personaje, string>? HeroeCurado;
    public event Action? RepetirAnimacionSolicitada;

    public bool EjecutarCombate(
        Personaje heroe,
        Enemigo enemigo,
        Func<string?>? obtenerAccion = null)
    {
        obtenerAccion ??= () => "4";

        EmitirMensaje($"\n⚔️ ¡Un {enemigo.Nombre} bloquea tu camino! {enemigo}");
        CombateIniciado?.Invoke(heroe, enemigo);

        int turno = 1;
        while (heroe.EstaVivo && enemigo.EstaVivo)
        {
            EmitirMensaje($"\n--- Turno {turno} ---");
            string recursoHeroe = heroe is Mago m
                ? $" | Maná: {m.Mana}/{m.ManaMaximo}"
                : heroe is Guerrero g
                    ? $" | Energía: {g.Energia}/{g.EnergiaMaxima}"
                    : string.Empty;
            EmitirMensaje($"Héroe:   {heroe.Nombre} [HP: {heroe.Vida}/{heroe.VidaMaxima}{recursoHeroe}]");
            EmitirMensaje($"Enemigo: {enemigo}");
            EmitirMensaje($"1) Ataque básico ({heroe.AtaqueTotal} ATK)");
            EmitirMensaje($"2) Habilidad especial: {heroe.NombreHabilidadEspecial}");
            EmitirMensaje("3) Usar poción del inventario");
            EmitirMensaje("4) Intentar huir");
            if (turno > 1 && RepetirAnimacionSolicitada is not null)
                EmitirMensaje("R) 🔁 Repetir última animación (no gasta turno)");

            string? opcion = obtenerAccion()?.Trim('\uFEFF', ' ', '\t', '\r', '\n');
            if (opcion is null)
                return false;

            bool turnoConsumido = true;

            switch (opcion.ToUpperInvariant())
            {
                case "1":
                    int danio = heroe.Atacar(enemigo);
                    HeroeAtaco?.Invoke(heroe, enemigo, false);
                    EmitirMensaje($"🗡️ {heroe.Nombre} golpea a {enemigo.Nombre} causando {danio} de daño.");
                    break;

                case "2":
                    var (mensajeHabilidad, danioHabilidad) = heroe.UsarHabilidadEspecial(enemigo);
                    HeroeAtaco?.Invoke(heroe, enemigo, true);
                    EmitirMensaje($"{mensajeHabilidad} (Daño: {danioHabilidad})");
                    break;

                case "3":
                    turnoConsumido = UsarPrimeraPocionDisponible(heroe);
                    break;

                case "4":
                    EmitirMensaje($"🏃 {heroe.Nombre} escapa tácticamente de la sala.");
                    return false;

                case "R":
                    RepetirAnimacionSolicitada?.Invoke();
                    turnoConsumido = false;
                    break;

                default:
                    EmitirMensaje("Opción inválida. Elige entre 1 y 4 (o R para repetir animación).");
                    turnoConsumido = false;
                    break;
            }

            if (!turnoConsumido)
                continue;

            // Verificar victoria del héroe
            if (!enemigo.EstaVivo)
            {
                EmitirMensaje($"\n🎉 ¡Has derrotado a {enemigo.Nombre}!");
                heroe.GanarOro(enemigo.RecompensaOro);
                bool subioNivel = heroe.GanarExperiencia(enemigo.RecompensaXp);

                EmitirMensaje($"💰 Recompensa: +{enemigo.RecompensaOro} oro, +{enemigo.RecompensaXp} XP.");
                if (subioNivel)
                {
                    EmitirMensaje($"⭐ ¡{heroe.Nombre} ha subido al Nivel {heroe.Nivel}! (HP: {heroe.Vida}/{heroe.VidaMaxima}, ATK: {heroe.AtaqueTotal})");
                }

                // =========================================================================
                // TODO (RETO 5 - Eventos y Desacoplamiento):
                // Dispara el evento EnemigoDerrotado pasando (heroe, enemigo) usando "?."
                // para que el sistema de logros en Program.cs reciba la notificación.
                // Ejemplo: EnemigoDerrotado?.Invoke(heroe, enemigo);
                // =========================================================================

                heroe.RetosActivos.NotificarEnemigoDerrotado?.Invoke(heroe, enemigo, EnemigoDerrotado);
                return true;
            }

            // Turno del enemigo (usa su Strategy)
            string accionEnemigo = enemigo.DecidirTurno(heroe);
            EnemigoAtaco?.Invoke(heroe, enemigo);
            EmitirMensaje(accionEnemigo);

            // Regeneración pasiva al final del turno (Maná para Magos, Energía para Guerreros)
            if (heroe is Mago mago && mago.EstaVivo)
                mago.RegenerarMana(5);
            else if (heroe is Guerrero guerrero && guerrero.EstaVivo)
                guerrero.RegenerarEnergia(8);

            turno++;
        }

        EmitirMensaje($"\n💀 {heroe.Nombre} ha caído en combate...");
        return false;
    }

    private bool UsarPrimeraPocionDisponible(Personaje heroe)
    {
        var usables = heroe.Inventario.ObtenerPorTipo<IUsable>().ToList();
        if (usables.Count == 0)
        {
            if (heroe.Inventario.Cantidad > 0)
            {
                EmitirMensaje("🎒 No se detectaron pociones usables. (Pista: revisa el TODO Reto 4A en Models/Inventario.cs).");
            }
            else
            {
                EmitirMensaje("🎒 No tienes pociones en tu inventario.");
            }
            return false;
        }

        IUsable pocion = usables[0];
        string resultado = pocion.Usar(heroe);
        HeroeCurado?.Invoke(heroe, pocion.Nombre);
        EmitirMensaje(resultado);

        if (pocion is Item itemConsumido)
        {
            heroe.Inventario.Quitar(itemConsumido);
        }

        return true;
    }

    private void EmitirMensaje(string mensaje)
    {
        MensajeRegistrado?.Invoke(mensaje);
    }
}
