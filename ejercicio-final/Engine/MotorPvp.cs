using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Engine;

public sealed record ResultadoTurnoPvp(
    bool TurnoConsumido,
    bool HuboRendicion,
    bool EsHabilidad,
    bool FueCuracion,
    string Mensaje,
    Personaje? Ganador);

/// <summary>
/// Motor de duelo 1v1 entre dos héroes (reutilizable en Local, LAN y WinForms).
/// Cuando uno de los dos cae o se rinde, declara ganador y el duelo termina.
/// </summary>
public class MotorPvp
{
    public event Action<string>? MensajeRegistrado;
    public event Action<Personaje, Personaje>? DueloIniciado;
    public event Action<Personaje, Personaje, bool, bool>? JugadorAtaco;
    public event Action<Personaje, string>? JugadorCurado;
    public event Action<Personaje, Personaje>? DueloFinalizado;

    public ResultadoTurnoPvp EjecutarTurno(Personaje atacante, Personaje defensor, string? opcion)
    {
        string codigo = (opcion ?? string.Empty).Trim('\uFEFF', ' ', '\t', '\r', '\n').ToUpperInvariant();
        if (string.IsNullOrEmpty(codigo))
            return new ResultadoTurnoPvp(false, false, false, false, "Elige una acción válida (1-4).", null);

        string mensaje;
        bool esHabilidad = false;
        bool fueCuracion = false;

        switch (codigo)
        {
            case "1":
                int danio = atacante.Atacar(defensor);
                mensaje = $"🗡️ {atacante.Nombre} golpea a {defensor.Nombre} causando {danio} de daño.";
                JugadorAtaco?.Invoke(atacante, defensor, false, false);
                break;

            case "2":
                var (msgHabilidad, danioHab) = atacante.UsarHabilidadEspecial(defensor);
                mensaje = $"{msgHabilidad} (Daño: {danioHab})";
                esHabilidad = true;
                JugadorAtaco?.Invoke(atacante, defensor, true, false);
                break;

            case "3":
                if (!IntentarUsarPocion(atacante, out string msgPocion))
                    return new ResultadoTurnoPvp(false, false, false, false, msgPocion, null);

                mensaje = msgPocion;
                fueCuracion = true;
                JugadorCurado?.Invoke(atacante, msgPocion);
                break;

            case "4":
                mensaje = $"🏳️ {atacante.Nombre} se rinde. ¡{defensor.Nombre} gana el duelo!";
                EmitirMensaje(mensaje);
                DueloFinalizado?.Invoke(defensor, atacante);
                return new ResultadoTurnoPvp(true, true, false, false, mensaje, defensor);

            default:
                return new ResultadoTurnoPvp(false, false, false, false, "Opción inválida. Elige entre 1 y 4.", null);
        }

        EmitirMensaje(mensaje);

        if (!defensor.EstaVivo)
        {
            string fin = $"🏆 ¡{atacante.Nombre} derrota a {defensor.Nombre} y gana el duelo 1v1!";
            EmitirMensaje(fin);
            DueloFinalizado?.Invoke(atacante, defensor);
            return new ResultadoTurnoPvp(true, false, esHabilidad, fueCuracion, $"{mensaje}\n{fin}", atacante);
        }

        if (atacante is Mago mago && mago.EstaVivo)
            mago.RegenerarMana(5);
        else if (atacante is Guerrero guerrero && guerrero.EstaVivo)
            guerrero.RegenerarEnergia(8);

        return new ResultadoTurnoPvp(true, false, esHabilidad, fueCuracion, mensaje, null);
    }

    public Personaje? EjecutarDueloLocal(
        Personaje jugador1,
        Personaje jugador2,
        Func<Personaje, Personaje, int, string?> obtenerAccion)
    {
        EmitirMensaje($"\n⚔️ ¡DUELO 1v1! {jugador1.Nombre} ({jugador1.ClaseHeroe} Nv.{jugador1.Nivel}) vs {jugador2.Nombre} ({jugador2.ClaseHeroe} Nv.{jugador2.Nivel})");
        DueloIniciado?.Invoke(jugador1, jugador2);

        int turno = 1;
        bool turnoDeJ1 = true;

        while (jugador1.EstaVivo && jugador2.EstaVivo)
        {
            Personaje atacante = turnoDeJ1 ? jugador1 : jugador2;
            Personaje defensor = turnoDeJ1 ? jugador2 : jugador1;

            EmitirMensaje($"\n--- Turno {turno} ({atacante.Nombre}) ---");
            EmitirMensaje(FormatearCombatiente("J1", jugador1));
            EmitirMensaje(FormatearCombatiente("J2", jugador2));
            EmitirMensaje($"1) Ataque básico ({atacante.AtaqueTotal} ATK)");
            EmitirMensaje($"2) Habilidad especial: {atacante.NombreHabilidadEspecial}");
            EmitirMensaje($"3) Usar poción ({atacante.Inventario.Objetos.OfType<IUsable>().Count()} disp.)");
            EmitirMensaje("4) Rendirse");

            string? accion = obtenerAccion(atacante, defensor, turno);
            if (accion is null)
            {
                DueloFinalizado?.Invoke(defensor, atacante);
                return defensor;
            }

            ResultadoTurnoPvp resultado = EjecutarTurno(atacante, defensor, accion);
            if (!resultado.TurnoConsumido)
            {
                if (!string.IsNullOrWhiteSpace(resultado.Mensaje))
                    EmitirMensaje(resultado.Mensaje);
                continue;
            }

            if (resultado.Ganador is not null)
                return resultado.Ganador;

            turnoDeJ1 = !turnoDeJ1;
            if (turnoDeJ1)
                turno++;
        }

        return jugador1.EstaVivo ? jugador1 : jugador2;
    }

    private static bool IntentarUsarPocion(Personaje atacante, out string mensaje)
    {
        var pociones = atacante.Inventario.Objetos.OfType<IUsable>().ToList();
        if (pociones.Count == 0)
        {
            mensaje = atacante.Inventario.Cantidad > 0
                ? "🎒 No hay pociones usables disponibles (revisa el Reto 4A o equipa tus objetos)."
                : $"🎒 {atacante.Nombre} no tiene pociones en su inventario.";
            return false;
        }

        IUsable pocion = pociones[0];
        mensaje = pocion.Usar(atacante);
        if (pocion is Item itemConsumido)
            atacante.Inventario.Quitar(itemConsumido);

        return true;
    }

    private static string FormatearCombatiente(string etiqueta, Personaje p)
    {
        string recurso = p is Mago m
            ? $" | Maná: {m.Mana}/{m.ManaMaximo}"
            : p is Guerrero g
                ? $" | Energía: {g.Energia}/{g.EnergiaMaxima}"
                : string.Empty;
        string armadura = p.ArmaduraEquipada is not null ? $" | DEF: -{p.ArmaduraEquipada.PorcentajeEntero}%" : string.Empty;
        return $"{etiqueta}: {p.Nombre} ({p.ClaseHeroe} Nv.{p.Nivel}) [HP: {p.Vida}/{p.VidaMaxima}{recurso} | ATK: {p.AtaqueTotal}{armadura}]";
    }

    private void EmitirMensaje(string mensaje) => MensajeRegistrado?.Invoke(mensaje);
}
