namespace RpgConsola.Items;

/// <summary>
/// Arma equipable que incrementa el ataque de un personaje (Composición).
/// </summary>
public class Arma : Item
{
    public int DanioExtra { get; }

    public Arma(string nombre, int danioExtra, Rareza rareza = Rareza.Comun, int precio = 20)
        : base(nombre, rareza, precio)
    {
        DanioExtra = Math.Max(0, danioExtra);
    }

    public override string ToString() => $"{Nombre} (+{DanioExtra} ATK) [{Rareza}]";
}
