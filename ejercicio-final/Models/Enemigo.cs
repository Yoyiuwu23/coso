using RpgConsola.Interfaces;

namespace RpgConsola.Models;

/// <summary>
/// Patrón Strategy (Nivel 7): define cómo decide su turno un enemigo.
/// </summary>
public interface IEstrategiaEnemigo
{
    string EjecutarTurno(Enemigo enemigo, ICombate objetivo);
}

public class EstrategiaAgresiva : IEstrategiaEnemigo
{
    public string EjecutarTurno(Enemigo enemigo, ICombate objetivo)
    {
        int danio = enemigo.Atacar(objetivo);
        return $"👹 {enemigo.Nombre} ataca ferozmente a {objetivo.Nombre} por {danio} de daño.";
    }
}

public class EstrategiaTactica : IEstrategiaEnemigo
{
    private bool _yaSeCuro;

    public string EjecutarTurno(Enemigo enemigo, ICombate objetivo)
    {
        if (!_yaSeCuro && enemigo.Vida <= enemigo.VidaMaxima * 0.4)
        {
            _yaSeCuro = true;
            int curado = enemigo.Curar((int)(enemigo.VidaMaxima * 0.3));
            return $"🧪 {enemigo.Nombre} usa una táctica defensiva y recupera {curado} HP.";
        }

        int danio = enemigo.Atacar(objetivo);
        return $"🗡️ {enemigo.Nombre} golpea con precisión a {objetivo.Nombre} por {danio} de daño.";
    }
}

/// <summary>
/// Entidad enemiga que implementa ICombate y usa una estrategia intercambiable.
/// </summary>
public class Enemigo : ICombate
{
    private int _vida;
    private readonly IEstrategiaEnemigo _estrategia;

    public string Nombre { get; }
    public int VidaMaxima { get; }
    public int Vida
    {
        get => _vida;
        private set => _vida = Math.Clamp(value, 0, VidaMaxima);
    }

    public int Ataque { get; }
    public int RecompensaXp { get; }
    public int RecompensaOro { get; }
    public bool EstaVivo => Vida > 0;

    public Enemigo(
        string nombre,
        int vidaMaxima,
        int ataque,
        int recompensaXp,
        int recompensaOro,
        IEstrategiaEnemigo? estrategia = null)
    {
        Nombre = nombre;
        VidaMaxima = Math.Max(1, vidaMaxima);
        Vida = VidaMaxima;
        Ataque = Math.Max(1, ataque);
        RecompensaXp = Math.Max(0, recompensaXp);
        RecompensaOro = Math.Max(0, recompensaOro);
        _estrategia = estrategia ?? new EstrategiaAgresiva();
    }

    public int Atacar(ICombate objetivo) => objetivo.RecibirDanio(Ataque);

    public int RecibirDanio(int cantidad)
    {
        int danioReal = Math.Max(1, cantidad);
        int vidaAnterior = Vida;
        Vida -= danioReal;
        return vidaAnterior - Vida;
    }

    public int Curar(int cantidad)
    {
        if (!EstaVivo || cantidad <= 0) return 0;
        int vidaAnterior = Vida;
        Vida += cantidad;
        return Vida - vidaAnterior;
    }

    public string DecidirTurno(ICombate objetivo) => _estrategia.EjecutarTurno(this, objetivo);

    public override string ToString() => $"{Nombre} [HP: {Vida}/{VidaMaxima} | ATK: {Ataque}]";
}
