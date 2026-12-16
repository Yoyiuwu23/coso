namespace RpgConsola.Items;

public enum Rareza
{
    Comun,
    Raro,
    Epico,
    Legendario
}

/// <summary>
/// Clase base abstracta para todos los objetos del RPG.
/// </summary>
public abstract class Item
{
    public string Nombre { get; }
    public Rareza Rareza { get; }
    public int Precio { get; }

    protected Item(string nombre, Rareza rareza, int precio)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del objeto no puede estar vacío.", nameof(nombre));

        Nombre = nombre;
        Rareza = rareza;
        Precio = Math.Max(0, precio);
    }

    public override string ToString() => $"{Nombre} [{Rareza}] ({Precio} oro)";
}
