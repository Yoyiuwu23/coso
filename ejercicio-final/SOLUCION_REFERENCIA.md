# 🔐 Soluciones de Referencia — Retos RPG y Mini-Retos de la Guía

> **Recomendación:** Intenta resolver primero cada [`TODO`](# "Marcador en el código que indica dónde debes escribir tu solución") siguiendo [INSTRUCCIONES.md](INSTRUCCIONES.md "Guía paso a paso de los 6 retos del ejercicio final") y los mini-retos de cada módulo. Usa estas secciones solo para verificar tu solución o desbloquearte.

---

## ⚔️ Parte 1: Retos `TODO` del Proyecto Final (`ejercicio-final/`)

### Reto 1 — `Models/Personaje.cs` (`SubirDeNivel`)

<details>
<summary>Ver solución del Reto 1</summary>

```csharp
protected virtual void SubirDeNivel()
{
    Nivel++;
    VidaMaxima += 20;
    AtaqueBase += 4;
    Vida = VidaMaxima;
}
```

</details>

---

### Reto 2A — `Models/Mago.cs` (`UsarHabilidadEspecial`)

<details>
<summary>Ver solución del Reto 2A</summary>

```csharp
public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
{
    const int costoMana = 20;

    if (Mana < costoMana)
    {
        int danioBasico = Atacar(objetivo);
        return ($"💨 {Nombre} no tiene maná suficiente y lanza un ataque básico.", danioBasico);
    }

    Mana -= costoMana;
    int danioMagico = AtaqueTotal * 2 + 12;
    int danioReal = objetivo.RecibirDanio(danioMagico);
    return ($"🔥 {Nombre} conjura ¡BOLA DE FUEGO! (Maná: {Mana}/{ManaMaximo})", danioReal);
}
```

</details>

---

### Reto 2B — `Models/Arquero.cs` (`UsarHabilidadEspecial`)

<details>
<summary>Ver solución del Reto 2B</summary>

```csharp
public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
{
    bool esCritico = _rng.NextDouble() < ProbabilidadCritico;

    if (esCritico)
    {
        int danioCalculado = (int)Math.Round(AtaqueTotal * 2.5);
        int danioReal = objetivo.RecibirDanio(danioCalculado);
        return ($"🎯 ¡GOLPE CRÍTICO! {Nombre} atraviesa a {objetivo.Nombre} con Flecha Precisa.", danioReal);
    }
    else
    {
        int danioCalculado = (int)Math.Round(AtaqueTotal * 1.3);
        int danioReal = objetivo.RecibirDanio(danioCalculado);
        return ($"🏹 {Nombre} dispara Flecha Precisa contra {objetivo.Nombre}.", danioReal);
    }
}
```

</details>

---

### Reto 3 — `Items/Pocion.cs` (`Usar`)

<details>
<summary>Ver solución del Reto 3</summary>

```csharp
public string Usar(Personaje usuario)
{
    int curado = usuario.Curar(PuntosCuracion);
    return $"🧪 {usuario.Nombre} bebe {Nombre} y recupera {curado} HP (HP: {usuario.Vida}/{usuario.VidaMaxima}).";
}
```

</details>

---

### Reto 4 — `Models/Inventario.cs` (`ObtenerPorTipo` y `ValorTotal`)

<details>
<summary>Ver solución del Reto 4</summary>

```csharp
public IEnumerable<TSubtipo> ObtenerPorTipo<TSubtipo>()
{
    return _objetos.OfType<TSubtipo>();
}

public int ValorTotal()
{
    return _objetos.Sum(item => item.Precio);
}
```

</details>

---

### Reto 5 — `Engine/MotorCombate.cs` (Disparar evento `EnemigoDerrotado`)

<details>
<summary>Ver solución del Reto 5</summary>

Dentro del bloque `if (!enemigo.EstaVivo)` en `EjecutarCombate`:

```csharp
EnemigoDerrotado?.Invoke(heroe, enemigo);
```

</details>

---

### Reto 6 — `Items/Armadura.cs` (`Mejorar`)

<details>
<summary>Ver solución del Reto 6</summary>

```csharp
public bool Mejorar(double incrementoPorcentaje)
{
    if (incrementoPorcentaje <= 0 || ReduccionPorcentaje >= ReduccionMaxima)
        return false;

    double anterior = ReduccionPorcentaje;
    ReduccionPorcentaje += incrementoPorcentaje;
    return ReduccionPorcentaje > anterior;
}
```

</details>

---

## 🧩 Parte 2: Soluciones de los Mini-Retos de la Guía (`00`–`13`)

### Nivel 0 — Mini-Reto (Lectura segura con `TryParse` + `switch expression`)

```csharp
int edad;
do
{
    Console.Write("Ingresa la edad de tu héroe: ");
} while (!int.TryParse(Console.ReadLine(), out edad) || edad <= 0);

string rango = edad switch
{
    < 18 => "Aprendiz",
    <= 50 => "Aventurero",
    _ => "Maestro Veterano"
};

Console.WriteLine($"Tu héroe de {edad} años comienza como {rango}.");
```

---

### Nivel 1 — Mini-Reto de Planificación (`Mercader` + `IComerciable`)

- Entre `Item` e `IComerciable`: flecha punteada con triángulo (`IComerciable <|.. Item` o `Item` implementa `IComerciable`) porque todo objeto comercializable debe exponer `Nombre` y `Precio`.
- Secuencia de compra: `Jugador` → `Mercader`: `SolicitarCompra(item)` → `Mercader` → `Jugador`: `GastarOro(precio)` → `Mercader` → `Inventario`: `Agregar(item)`.

---

### Nivel 2 — Mini-Reto (`Cofre`)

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

### Nivel 3 — Mini-Reto (Sistema de `Maná` encapsulado)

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

### Nivel 4 — Mini-Reto (`Arquero : Personaje`)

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

### Nivel 5 — Mini-Reto (`IEnvenenable` + `DagaVenenosa`)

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

### Nivel 6 — Mini-Reto (`ValorTotal()` y `ObjetoAgregado`)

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

### Nivel 8 — Mini-Reto (`AnimarSubidaNivel`)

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

### Nivel 9 — Mini-Reto (`ListarPorClase` + Consulta SQL `LEFT JOIN`)

**1. Método en C# (`RepositorioPartidas`):**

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

**2. Consulta analítica SQL (objetos de rareza `'Epico'` por héroe):**

```sql
SELECT
    p.NombreHeroe,
    COUNT(i.Id) AS ObjetosEpicos
FROM Partidas p
LEFT JOIN InventarioItems i
    ON i.PartidaId = p.Id AND i.Rareza = 'Epico'
GROUP BY p.Id, p.NombreHeroe
ORDER BY ObjetosEpicos DESC;
```

*(Nota cómo `i.Rareza = 'Epico'` va dentro del `ON` y no en el `WHERE` para que sigan apareciendo los héroes que tienen `0` objetos épicos).*

---

### Nivel 10 — Mini-Reto (`KeyPreview` y Atajos de Teclado en `FormJuego`)

```csharp
// En el constructor de FormJuego:
KeyPreview = true;
KeyDown += FormJuego_KeyDown;

private void FormJuego_KeyDown(object? sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.R)
    {
        RepetirUltimaAnimacion();
        e.Handled = true;
    }
    else if (e.KeyCode == Keys.A && _btnAtacar.Enabled)
    {
        EjecutarAccionCombate("1");
        e.Handled = true;
    }
}
```

---

### Nivel 11 — Mini-Reto (`Heroe_EquiparArma_AumentaAtaqueTotalSinAcumularArmas`)

```csharp
[Fact]
public void Heroe_EquiparArma_AumentaAtaqueTotalSinAcumularArmas()
{
    var heroe = new Guerrero("Kael");
    Assert.Equal(heroe.AtaqueBase, heroe.AtaqueTotal);

    heroe.EquiparArma(new Arma("Hacha", 7));
    Assert.Equal(heroe.AtaqueBase + 7, heroe.AtaqueTotal);

    heroe.EquiparArma(new Arma("Espada", 12));
    Assert.Equal(heroe.AtaqueBase + 12, heroe.AtaqueTotal);
}
```

### Nivel 12 — Mini-Reto (Resumen de Turnos y % de Vida Restante al Ganar 1v1)

```csharp
int porcentajeVidaRestante = (int)Math.Round(ganador.Vida * 100.0 / Math.Max(1, ganador.VidaMaxima));
string resumen = $"🏁 Duelo finalizado tras {turno} turno(s). A {ganador.Nombre} le quedó {porcentajeVidaRestante}% HP.";
```

### Nivel 13 — Mini-Reto (`GenerarFanfarriaVictoriaWav`)

```csharp
public static byte[] GenerarFanfarriaVictoriaWav(double volumen = 0.16)
{
    NotaMusical[] fanfarria =
    {
        new(523.25, 0.12), // C5
        new(659.25, 0.12), // E5
        new(783.99, 0.12), // G5
        new(1046.50, 0.36) // C6
    };
    return SintetizadorNotasAWav(fanfarria, bajos: null, volumen);
}
```

---

⬅️ [Volver a INSTRUCCIONES.md](INSTRUCCIONES.md) | 🏠 [Volver al índice](../README.md)
