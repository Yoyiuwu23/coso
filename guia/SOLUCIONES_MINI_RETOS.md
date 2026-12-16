# 🧩 Soluciones de Referencia — Mini-Retos de la Guía (`01`–`09`)

Aquí tienes una implementación de referencia para cada **Mini-Reto** que aparece al final de los módulos teóricos de la carpeta `guia/`.

---

## Nivel 1 — Mini-Reto de Planificación (`Mercader` + `IComerciable`)

- Entre `Item` e `IComerciable`: flecha punteada con triángulo (`IComerciable <|.. Item` o `Item` implementa `IComerciable`) porque todo objeto comercializable debe exponer `Nombre` y `Precio`.
- Secuencia de compra: `Jugador` → `Mercader`: `SolicitarCompra(item)` → `Mercader` → `Jugador`: `GastarOro(precio)` → `Mercader` → `Inventario`: `Agregar(item)`.

---

## Nivel 2 — Mini-Reto (`Cofre`)

```csharp
public class Cofre
{
    public string Contenido { get; set; }
    public int Oro { get; set; }
    public bool EstaAbierto { get; private set; } = false;

    public Cofre(string contenido, int oro)
    {
        Contenido = contenido;
        Oro = oro;
    }

    public void Abrir()
    {
        if (EstaAbierto)
        {
            Console.WriteLine("El cofre está vacío.");
            return;
        }

        EstaAbierto = true;
        Console.WriteLine($"¡Encontraste {Contenido} y {Oro} monedas de oro!");
    }
}
```

---

## Nivel 3 — Mini-Reto (Sistema de `Maná` encapsulado)

```csharp
private int _mana;
public int ManaMaximo { get; private set; }
public int Mana
{
    get => _mana;
    private set => _mana = Math.Clamp(value, 0, ManaMaximo);
}

public bool ConsumirMana(int costo)
{
    if (costo <= 0 || Mana < costo)
        return false;

    Mana -= costo;
    return true;
}

public void RegenerarMana(int cantidad)
{
    if (cantidad > 0)
        Mana += cantidad;
}
```

---

## Nivel 4 — Mini-Reto (`Arquero : Personaje`)

```csharp
public class ArqueroEjemplo : Personaje
{
    private static readonly Random _rng = new();

    public ArqueroEjemplo(string nombre) : base(nombre, vidaMaxima: 100, ataqueBase: 14) { }

    public override void UsarHabilidadEspecial(Personaje objetivo)
    {
        bool esCritico = _rng.NextDouble() < 0.50;
        double multiplicador = esCritico ? 2.5 : 1.4;
        int danio = (int)Math.Round(AtaqueBase * multiplicador);
        Console.WriteLine(esCritico ? "🎯 ¡Crítico!" : "🏹 Flecha precisa.");
        objetivo.RecibirDanio(danio);
    }
}
```

---

## Nivel 5 — Mini-Reto (`IEnvenenable` + `DagaVenenosa`)

```csharp
public interface IEnvenenable
{
    void AplicarVeneno(int danioPorTurno, int turnos);
}

public class DagaVenenosa : Arma
{
    public DagaVenenosa() : base("Daga Venenosa", danioExtra: 6, Rareza.Raro, precio: 40) { }

    public void Golpear(ICombate objetivo)
    {
        if (objetivo is IEnvenenable envenenable)
            envenenable.AplicarVeneno(danioPorTurno: 4, turnos: 3);
    }
}
```

---

## Nivel 6 — Mini-Reto (`ValorTotal()` y `ObjetoAgregado`)

```csharp
public event Action<T>? ObjetoAgregado;

public bool Agregar(T objeto)
{
    if (_objetos.Count >= CapacidadMaxima)
        return false;

    _objetos.Add(objeto);
    ObjetoAgregado?.Invoke(objeto);
    return true;
}

public int ValorTotal() => _objetos.Sum(item => item.Precio);
```

---

## Nivel 8 — Mini-Reto (`AnimarSubidaNivel`)

```csharp
public void AnimarSubidaNivel(Personaje heroe)
{
    if (!Habilitado) return;

    string[] sHeroe = ObtenerSpriteHeroe(heroe);
    string[] chispas = { "  ✦   ▲   ✦  ", " ★  ✦   ✦  ★ ", "  ▲   ★   ▲  " };
    var frames = new List<string[]>();

    foreach (string c in chispas)
    {
        var cuadro = new string[AltoSprite + 1];
        cuadro[0] = $"   {c}".PadRight(24);
        for (int i = 0; i < AltoSprite; i++)
            cuadro[i + 1] = $"    {sHeroe[i]}".PadRight(24);
        frames.Add(cuadro);
    }

    ReproducirSecuencia(frames, $"NIVEL {heroe.Nivel} ALCANZADO");
}
```

---

## Nivel 9 — Mini-Reto (`ListarPorClase` en SQLite)

```csharp
public IReadOnlyList<ResumenPartida> ListarPorClase(string claseHeroe)
{
    var lista = new List<ResumenPartida>();
    using var conexion = AbrirConexion();
    using var cmd = conexion.CreateCommand();
    cmd.CommandText = """
        SELECT Id, NombreHeroe, ClaseHeroe, Nivel, SalaActual, EnemigosDerrotados, ActualizadoEn
        FROM Partidas
        WHERE ClaseHeroe = $clase
        ORDER BY Id DESC;
        """;
    cmd.Parameters.AddWithValue("$clase", claseHeroe);

    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        lista.Add(new ResumenPartida(
            reader.GetInt64(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetInt32(3),
            reader.GetInt32(4),
            reader.GetInt32(5),
            reader.GetString(6)));
    }
    return lista;
}
```

---

⬅️ [Cheat Sheet POO y C#](CHEATSHEET_POO_CSHARP.md) | 🏠 [Volver al índice](../README.md)
