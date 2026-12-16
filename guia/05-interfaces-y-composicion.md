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
// Contrato 1: cualquier clase que implemente ICombate promete tener Nombre, EstaVivo, RecibirDanio y Atacar
public interface ICombate
{
    string Nombre { get; }          // Propiedad de solo lectura exigida
    bool EstaVivo { get; }          // Propiedad booleana exigida
    void RecibirDanio(int cantidad);
    void Atacar(ICombate objetivo); // Recibe otro ICombate (héroe, enemigo, barril, etc.)
}

// Contrato 2: cualquier objeto consumible promete tener un método Usar(Personaje)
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
// Enum: lista fija de valores permitidos para la rareza de un objeto
public enum Rareza
{
    Comun,
    Raro,
    Epico,
    Legendario
}

// Record: tipo compacto e inmutable para guardar datos (C# genera constructor, propiedades y ToString solo)
public record BonoEstadisticas(int AtaqueExtra, int CriticoExtra);

// Clase base abstracta para todo lo que cabe en el inventario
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

// Arma hereda de Item y añade DanioExtra (con parámetros opcionales para Rareza y Precio)
public class Arma : Item
{
    public int DanioExtra { get; }

    public Arma(string nombre, int danioExtra, Rareza rareza = Rareza.Comun, int precio = 20)
        : base(nombre, rareza, precio) // Envía los datos comunes al constructor de Item
    {
        DanioExtra = danioExtra;
    }
}

// PocionCurativa hereda de Item Y ADEMÁS firma el contrato IUsable (herencia + interfaz)
public class PocionCurativa : Item, IUsable
{
    public int PuntosCuracion { get; }

    public PocionCurativa(string nombre, int puntosCuracion, int precio = 15)
        : base(nombre, Rareza.Comun, precio)
    {
        PuntosCuracion = puntosCuracion;
    }

    // Cumple el contrato IUsable: al usarla, cura al personaje y avisa en consola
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

    // Arma? indica que puede ser null (el guerrero puede empezar desarmado)
    public Arma? ArmaEquipada { get; private set; } // Relación "tiene un"

    // Si ArmaEquipada existe, suma su DanioExtra; si es null, suma 0
    public int AtaqueTotal => AtaqueBase + (ArmaEquipada?.DanioExtra ?? 0);

    public GuerreroEquipable(string nombre, int ataqueBase)
    {
        Nombre = nombre;
        AtaqueBase = ataqueBase;
    }

    // Cambia el arma equipada en cualquier momento de la partida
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
// Conjunto cerrado de tipos de daño posibles (imposible escribir mal "Fuego")
public enum TipoDanio { Fisico, Fuego, Hielo, Veneno }

// Record posicional: en una declaración creas un paquete inmutable con esas 5 propiedades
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
