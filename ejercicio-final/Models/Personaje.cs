using RpgConsola.Engine;
using RpgConsola.Interfaces;
using RpgConsola.Items;

namespace RpgConsola.Models;

/// <summary>
/// Clase base abstracta para todos los héroes jugables (Niveles 2, 3, 4 y 5).
/// </summary>
public abstract class Personaje : ICombate
{
    private int _vida;

    public string Nombre { get; }
    public abstract string ClaseHeroe { get; }
    public abstract string NombreHabilidadEspecial { get; }

    public int Nivel { get; protected set; } = 1;
    public int Experiencia { get; private set; }
    public int ExperienciaParaSiguienteNivel => Nivel * 50;

    public int VidaMaxima { get; protected set; }
    public int Vida
    {
        get => _vida;
        protected set => _vida = Math.Clamp(value, 0, VidaMaxima);
    }

    public int AtaqueBase { get; protected set; }
    public int Oro { get; private set; }
    public bool EstaVivo => Vida > 0;

    // Composición: un Personaje TIENE Arma, Armadura e Inventario genérico
    public Arma? ArmaEquipada { get; private set; }
    public Armadura? ArmaduraEquipada { get; private set; }
    public Inventario<Item> Inventario { get; } = new(capacidadMaxima: 12);
    public ContextoRetosPersonaje RetosActivos { get; } = new();

    public int AtaqueTotal => AtaqueBase + (ArmaEquipada?.DanioExtra ?? 0);

    protected Personaje(string nombre, int vidaMaxima, int ataqueBase, int oroInicial = 30)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del héroe no puede estar vacío.", nameof(nombre));

        if (vidaMaxima <= 0)
            throw new ArgumentOutOfRangeException(nameof(vidaMaxima));

        Nombre = nombre.Trim();
        VidaMaxima = vidaMaxima;
        Vida = vidaMaxima;
        AtaqueBase = Math.Max(1, ataqueBase);
        Oro = Math.Max(0, oroInicial);
    }

    public virtual int Atacar(ICombate objetivo)
    {
        return objetivo.RecibirDanio(AtaqueTotal);
    }

    public virtual int RecibirDanio(int cantidad)
    {
        int danioTrasArmadura = ArmaduraEquipada is not null
            ? ArmaduraEquipada.AplicarReduccion(cantidad)
            : Math.Max(1, cantidad);

        int danioReal = Math.Max(1, danioTrasArmadura);
        int vidaAnterior = Vida;
        Vida -= danioReal;
        return vidaAnterior - Vida;
    }

    public int Curar(int cantidad)
    {
        if (!EstaVivo || cantidad <= 0)
            return 0;

        int vidaAnterior = Vida;
        Vida += cantidad;
        return Vida - vidaAnterior;
    }

    public void EquiparArma(Arma arma)
    {
        ArmaEquipada = arma;
    }

    internal void AplicarSubidaNivelDesdeReto(int nivel, int vidaMaxima, int ataqueBase, int vida)
    {
        Nivel = Math.Max(1, nivel);
        VidaMaxima = Math.Max(1, vidaMaxima);
        AtaqueBase = Math.Max(1, ataqueBase);
        Vida = Math.Clamp(vida, 0, VidaMaxima);
    }

    public void ReiniciarRetosPersonalizados()
    {
        RetosActivos.Limpiar();
        Inventario.ObtenerPorTipoCustom = null;
        Inventario.ValorTotalCustom = null;
    }

    public bool MejorarArmaduraEquipada(double incrementoPorcentaje)
    {
        if (ArmaduraEquipada is null)
            return false;

        return RetosActivos.MejorarArmadura?.Invoke(ArmaduraEquipada, incrementoPorcentaje)
            ?? ArmaduraEquipada.Mejorar(incrementoPorcentaje);
    }

    public void EquiparArmadura(Armadura armadura)
    {
        ArmaduraEquipada = armadura;
    }

    internal void RestaurarProgreso(int nivel, int experiencia, int vidaMaxima, int vida, int ataqueBase, int oro)
    {
        Nivel = Math.Max(1, nivel);
        Experiencia = Math.Max(0, experiencia);
        VidaMaxima = Math.Max(1, vidaMaxima);
        Vida = Math.Clamp(vida, 1, VidaMaxima);
        AtaqueBase = Math.Max(1, ataqueBase);
        Oro = Math.Max(0, oro);
    }

    public void GanarOro(int cantidad)
    {
        if (cantidad > 0)
            Oro += cantidad;
    }

    public bool GastarOro(int costo)
    {
        if (costo <= 0 || costo > Oro)
            return false;

        Oro -= costo;
        return true;
    }

    /// <summary>
    /// Añade experiencia y sube de nivel si alcanza el umbral requerido.
    /// Devuelve true si el personaje subió al menos un nivel.
    /// </summary>
    public bool GanarExperiencia(int xp)
    {
        if (xp <= 0) return false;

        Experiencia += xp;
        bool subioNivel = false;

        while (Experiencia >= ExperienciaParaSiguienteNivel)
        {
            Experiencia -= ExperienciaParaSiguienteNivel;
            SubirDeNivel();
            subioNivel = true;
        }

        return subioNivel;
    }

    protected virtual void SubirDeNivel()
    {
        if (RetosActivos.SubirDeNivel is { } retoPersonalizado)
        {
            retoPersonalizado(this);
            return;
        }

        // =========================================================================
        // TODO (RETO 1 - Encapsulamiento y Estado):
        // Implementa la subida de nivel del héroe:
        // 1. Incrementa Nivel en 1.
        // 2. Aumenta VidaMaxima en 20.
        // 3. Aumenta AtaqueBase en 4.
        // 4. Restaura la Vida al máximo (Vida = VidaMaxima).
        // =========================================================================

        Nivel++; // Stub mínimo para evitar bucle infinito en GanarExperiencia
    }

    /// <summary>
    /// Cada clase derivada define su propia habilidad especial (Polimorfismo).
    /// </summary>
    public abstract (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo);

    public virtual string ObtenerResumenEstado()
    {
        string armaTexto = ArmaEquipada is not null ? ArmaEquipada.Nombre : "Sin arma";
        string armaduraTexto = ArmaduraEquipada is not null
            ? $"{ArmaduraEquipada.Nombre} (-{ArmaduraEquipada.PorcentajeEntero}%)"
            : "Sin armadura";

        return $"{Nombre} ({ClaseHeroe} Nv.{Nivel}) | HP: {Vida}/{VidaMaxima} | ATK: {AtaqueTotal} ({armaTexto}) | DEF: {armaduraTexto} | XP: {Experiencia}/{ExperienciaParaSiguienteNivel} | Oro: {Oro}";
    }

    public string ObtenerBarraExperiencia(int ancho = 20)
    {
        int longitud = Math.Max(4, ancho);
        int maximo = Math.Max(1, ExperienciaParaSiguienteNivel);
        int xpAcotada = Math.Clamp(Experiencia, 0, maximo);
        int llenos = (int)Math.Round(xpAcotada * (double)longitud / maximo);
        int porcentaje = (int)Math.Round(xpAcotada * 100.0 / maximo);
        string barra = new string('█', llenos) + new string('░', longitud - llenos);
        return $"[{barra}] {Experiencia}/{ExperienciaParaSiguienteNivel} XP ({porcentaje}%)";
    }
}
