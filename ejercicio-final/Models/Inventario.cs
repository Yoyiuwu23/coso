using RpgConsola.Items;

namespace RpgConsola.Models;

/// <summary>
/// Inventario genérico con restricción de tipo (Nivel 6).
/// </summary>
public class Inventario<T> where T : Item
{
    private readonly List<T> _objetos = new();

    public int CapacidadMaxima { get; }
    public int Cantidad => _objetos.Count;
    public IReadOnlyList<T> Objetos => _objetos.AsReadOnly();

    internal Func<IReadOnlyList<T>, Type, IEnumerable<object>>? ObtenerPorTipoCustom { get; set; }
    internal Func<IReadOnlyList<T>, int>? ValorTotalCustom { get; set; }

    public Inventario(int capacidadMaxima = 10)
    {
        if (capacidadMaxima <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacidadMaxima), "La capacidad debe ser mayor a 0.");

        CapacidadMaxima = capacidadMaxima;
    }

    public bool Agregar(T objeto)
    {
        if (_objetos.Count >= CapacidadMaxima)
            return false;

        _objetos.Add(objeto);
        return true;
    }

    public bool Quitar(T objeto) => _objetos.Remove(objeto);

    public IEnumerable<TSubtipo> ObtenerPorTipo<TSubtipo>()
    {
        if (ObtenerPorTipoCustom is not null)
            return ObtenerPorTipoCustom(_objetos, typeof(TSubtipo)).Cast<TSubtipo>();

        // =========================================================================
        // TODO (RETO 4A - Genéricos y LINQ):
        // Usa LINQ (OfType<TSubtipo>()) sobre _objetos para devolver solo los
        // elementos que coincidan con el tipo o interfaz TSubtipo.
        // =========================================================================

        return Enumerable.Empty<TSubtipo>();
    }

    public int ValorTotal()
    {
        if (ValorTotalCustom is not null)
            return ValorTotalCustom(_objetos);

        // =========================================================================
        // TODO (RETO 4B - Genéricos y LINQ):
        // Usa LINQ (Sum) para devolver la suma de Precio de todos los objetos en _objetos.
        // =========================================================================

        return 0;
    }
}
