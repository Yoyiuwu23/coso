namespace RpgConsola.Items;

/// <summary>
/// Armadura equipable que reduce el daño recibido en un porcentaje (Composición).
/// </summary>
public class Armadura : Item
{
    public const double ReduccionMinima = 0.05;
    public const double ReduccionMaxima = 0.75;

    private double _reduccionPorcentaje;

    /// <summary>
    /// Porcentaje de mitigación expresado entre 0.05 (5%) y 0.75 (75%).
    /// </summary>
    public double ReduccionPorcentaje
    {
        get => _reduccionPorcentaje;
        private set => _reduccionPorcentaje = Math.Clamp(value, ReduccionMinima, ReduccionMaxima);
    }

    public int PorcentajeEntero => (int)Math.Round(ReduccionPorcentaje * 100);

    public Armadura(
        string nombre,
        double reduccionPorcentaje,
        Rareza rareza = Rareza.Comun,
        int precio = 25)
        : base(nombre, rareza, precio)
    {
        ReduccionPorcentaje = reduccionPorcentaje;
    }

    /// <summary>
    /// Calcula el daño restante tras aplicar el porcentaje de mitigación de la armadura.
    /// </summary>
    public int AplicarReduccion(int danioEntrante)
    {
        if (danioEntrante <= 0)
            return 0;

        double factor = 1.0 - ReduccionPorcentaje;
        return Math.Max(1, (int)Math.Round(danioEntrante * factor));
    }

    internal void EstablecerReduccionDesdeReto(double nuevaReduccion)
    {
        ReduccionPorcentaje = nuevaReduccion;
    }

    /// <summary>
    /// Refuerza la armadura en la forja aumentando su porcentaje de reducción.
    /// </summary>
    public bool Mejorar(double incrementoPorcentaje)
    {
        // =========================================================================
        // TODO (RETO 6 - Encapsulamiento y Armaduras):
        // Permite reforzar la armadura en la tienda:
        // 1. Si incrementoPorcentaje <= 0 o ReduccionPorcentaje >= ReduccionMaxima,
        //    devuelve false.
        // 2. Guarda el valor anterior de ReduccionPorcentaje, súmale incrementoPorcentaje
        //    (el setter con Math.Clamp evitará superar el 75%).
        // 3. Devuelve true si ReduccionPorcentaje aumentó respecto al valor anterior.
        // =========================================================================

        return false;
    }

    public override string ToString() => $"{Nombre} (-{PorcentajeEntero}% daño) [{Rareza}]";
}
