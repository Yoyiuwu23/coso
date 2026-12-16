# 🟡 Nivel 5: Interfaces, Composición, Enums y Records

> **Objetivo:** Diseñar sistemas flexibles de equipamiento, pociones y habilidades combinando contratos (**interfaces**) y **composición** ("tiene un") en lugar de herencias rígidas.

---

## 1. ¿Qué es una Interfaz (`interface`)?

En C#, una clase solo puede heredar de **una** clase padre, pero puede implementar **múltiples interfaces**.

Una interfaz define un **[contrato de capacidades](# "Lista de propiedades y métodos que una clase se compromete a implementar sin heredar código")** ("puede hacer X") sin importar qué sea la clase:
- Un `Personaje` y un `BarrilExplosivo` no son parientes, pero ambos pueden implementar `IDaniable`.
- Una `Pocion` y un `Pergamino` son objetos diferentes, pero ambos pueden implementar `IUsable`.

Por convención en C#, las interfaces comienzan con `I` mayúscula.

```csharp
public interface ICombate
{
    string Nombre { get; }
    bool EstaVivo { get; }
    void RecibirDanio(int cantidad);
    void Atacar(ICombate objetivo);
}

public interface IUsable
{
    void Usar(Personaje usuario);
}
```
**¿Qué hacen estas interfaces?** Solo declaran *qué* deben saber hacer las clases (firmas sin implementación). Así el motor de combate puede pelear contra cualquier `ICombate` sin importar si es un `Guerrero` o un `Goblin`.

---

## 2. Composición sobre Herencia ("tiene un" vs. "es un")

Imagina que un héroe puede equipar distintas armas durante la aventura: una espada oxidada al principio, un hacha de fuego después, o un bastón arcano.

- ❌ **Con herencia (rígido):** `GuerreroConEspada`, `GuerreroConHacha`, `GuerreroConEspadaDeFuego`... (explosión de clases).
- ✅ **Con [composición](# "Un objeto contiene referencias a otros objetos cambiables en tiempo de ejecución ('tiene un')") (flexible):** Un `Personaje` **tiene un** `Arma? ArmaEquipada` que puede cambiarse en tiempo de ejecución.

```csharp
public enum Rareza
{
    Comun,
    Raro,
    Epico,
    Legendario
}

public record BonoEstadisticas(int AtaqueExtra, int CriticoExtra);

public abstract class Item
{
    public string Nombre { get; }
    public Rareza Rareza { get; }
    public int Precio { get; }

    protected Item(string nombre, Rareza rareza, int precio)
    {
        Nombre = nombre;
        Rareza = rareza;
        Precio = precio;
    }
}

public class Arma : Item
{
    public int DanioExtra { get; }

    public Arma(string nombre, int danioExtra, Rareza rareza = Rareza.Comun, int precio = 20)
        : base(nombre, rareza, precio)
    {
        DanioExtra = danioExtra;
    }
}

public class PocionCurativa : Item, IUsable
{
    public int PuntosCuracion { get; }

    public PocionCurativa(string nombre, int puntosCuracion, int precio = 15)
        : base(nombre, Rareza.Comun, precio)
    {
        PuntosCuracion = puntosCuracion;
    }

    public void Usar(Personaje usuario)
    {
        usuario.Curar(PuntosCuracion);
        Console.WriteLine($"🧪 {usuario.Nombre} bebe {Nombre} (+{PuntosCuracion} HP).");
    }
}
```

**¿Qué hace este bloque?** Separa los tipos de objetos usando **herencia** (`Arma` y `PocionCurativa` comparten `Nombre`, `Rareza` y `Precio` desde `Item`) e **interfaces** (solo `PocionCurativa` implementa `IUsable`, porque una espada no se bebe).

### Integrando la composición en `Personaje`

```csharp
public class GuerreroEquipable
{
    public string Nombre { get; }
    public int AtaqueBase { get; }
    public Arma? ArmaEquipada { get; private set; } // Relación "tiene un"

    public int AtaqueTotal => AtaqueBase + (ArmaEquipada?.DanioExtra ?? 0);

    public GuerreroEquipable(string nombre, int ataqueBase)
    {
        Nombre = nombre;
        AtaqueBase = ataqueBase;
    }

    public void EquiparArma(Arma nuevaArma)
    {
        ArmaEquipada = nuevaArma;
        Console.WriteLine($"🗡️ {Nombre} equipa '{nuevaArma.Nombre}' (+{nuevaArma.DanioExtra} ATK).");
    }
}
```

**¿Qué hace este diseño?** En lugar de crear clases fijas como `GuerreroConEspadaDeFuego`, `GuerreroEquipable` **contiene** una referencia cambiante a `Arma?`. Cada vez que llamas a `EquiparArma(...)`, `AtaqueTotal` se recalcula solo. Observa también cómo `?.` (*null-conditional*) y `??` (*null-coalescing*) evitan `NullReferenceException` cuando `ArmaEquipada` es `null`.

---

## 3. Tipos `enum` y `record` en C# Moderno

- **[`enum`](# "Conjunto cerrado de constantes con nombre (ej. Rareza.Epico) que evita errores de tipeo en strings")**: Evita "cadenas mágicas" (`"fuego"`, `"FUEGO"`, `"feugo"`). Garantiza seguridad en tiempo de compilación (`TipoDanio.Fuego`, `Rareza.Epico`).
- **[`record`](# "Tipo inmutable pensado para transportar datos; genera igualdad por contenido y ToString automático")**: Crea objetos de valor inmutables con comparación por contenido automática y `ToString()` legible. Perfecto para resultados de combate:

```csharp
public enum TipoDanio { Fisico, Fuego, Hielo, Veneno }

public record ResultadoAtaque(
    string Atacante,
    string Objetivo,
    int DanioCausado,
    bool EsCritico,
    TipoDanio Tipo
);
```
**¿Qué hace este código?** `TipoDanio` restringe las categorías válidas a 4 opciones, y `ResultadoAtaque` empaqueta el resumen de un golpe para devolverlo o imprimirlo (`Console.WriteLine(resultado)` ya lo formatea automáticamente).

---

## 4. Diferencia rápida: Clase Abstracta vs. Interfaz

| Característica | Clase Abstracta (`abstract class`) | Interfaz (`interface`) |
| :--- | :--- | :--- |
| Relación | **Es un** (`Guerrero` es un `Personaje`) | **Puede hacer** (`Pocion` es `IUsable`) |
| Herencia múltiple | No (solo una clase base) | Sí (tantas interfaces como necesites) |
| Estado (campos) | Puede tener campos y constructores | Define contratos (propiedades/métodos) |
| Cuándo usarla | Compartir código base y estado común | Desacoplar módulos y mezclar capacidades |

---

## 🧪 Mini-Reto del Nivel 5

Crea una interfaz `IEnvenenable` con un método `AplicarVeneno(int danioPorTurno, int turnos)` y una clase `DagaVenenosa : Arma` que aplique veneno al golpear. Piensa cómo un `Guerrero` o un `Enemigo` pueden compartir ese contrato sin cambiar su herencia.

---

## 📌 Resumen

- Las **interfaces** definen contratos reutilizables entre clases que no comparten herencia.
- Prefiere **composición** (`Personaje` tiene `Arma`, tiene `Inventario`) cuando las piezas puedan cambiar dinámicamente.
- Usa **`enum`** para conjuntos cerrados de opciones y **`record`** para datos inmutables.

---

⬅️ [Nivel 4 — Herencia y Polimorfismo](04-herencia-y-polimorfismo.md) | ➡️ **Siguiente:** [Nivel 6 — Genéricos, Colecciones y Eventos](06-colecciones-genericos-y-eventos.md)
