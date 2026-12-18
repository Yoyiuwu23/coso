# 🔴 Nivel 7: Principios SOLID y Patrones de Diseño en un RPG

> **Objetivo:** Escribir arquitectura orientada a objetos limpia, mantenible y fácil de ampliar usando principios **SOLID** y patrones clásicos (**Strategy** y **Factory**).

---

## 1. Principios SOLID Aplicados a tu RPG

| Principio | Significado | Ejemplo en el RPG |
| :--- | :--- | :--- |
| **[S — Single Responsibility](# "Principio de Responsabilidad Única: cada clase tiene una sola razón para cambiar")** | Una clase debe tener una única razón para cambiar. | `Personaje` maneja sus stats y vida; `MotorCombate` coordina turnos; `FabricaEnemigos` crea monstruos. |
| **[O — Open/Closed](# "Abierto a extensión, cerrado a modificación: añade clases nuevas sin editar el motor")** | Abierto a extensión, cerrado a modificación. | Puedes crear una clase `Paladin : Personaje` sin tocar `MotorCombate`. |
| **[L — Liskov Substitution](# "Sustitución de Liskov: cualquier subclase puede usarse donde se espera la clase padre sin errores")** | Toda subclase debe poder reemplazar a su clase base sin romper nada. | Cualquier `Personaje` (`Guerrero`, `Mago`, `Arquero`) funciona igual dentro de `MotorCombate`. |
| **[I — Interface Segregation](# "Segregación de Interfaces: es mejor tener interfaces pequeñas y específicas que una gigante")** | Varias interfaces pequeñas mejor que una gigante. | Separar `ICombate` de `IUsable` para no obligar a un `Enemigo` a implementar `Usar()`. |
| **[D — Dependency Inversion](# "Inversión de Dependencias: depende de interfaces/abstracciones, no de clases concretas")** | Depender de abstracciones, no de clases concretas. | El motor recibe `ICombate` o `IEstrategiaIA`, no clases concretas atadas a un solo monstruo. |

---

## 2. Patrón Strategy: Comportamientos Intercambiables (IA de Enemigos)

Imagina que tienes enemigos con personalidades distintas:
- **Agresivo:** Siempre ataca con fuerza.
- **Defensivo / Curador:** Si su vida baja del 35%, se cura; si no, ataca.
- **Jefe Furia:** Alterna ataques normales con golpes devastadores.

En vez de escribir un `switch` gigante dentro de `Enemigo`, encapsulamos cada comportamiento detrás de una interfaz (**[Strategy](# "Patrón de diseño que encapsula algoritmos intercambiables en clases separadas bajo una misma interfaz")**):

```csharp
public interface IEstrategiaCombate
{
    void EjecutarTurno(Enemigo atacante, Personaje objetivo);
}

public class EstrategiaAgresiva : IEstrategiaCombate
{
    public void EjecutarTurno(Enemigo atacante, Personaje objetivo)
    {
        Console.WriteLine($"💢 {atacante.Nombre} arremete con furia!");
        atacante.Atacar(objetivo);
    }
}

public class EstrategiaTactica : IEstrategiaCombate
{
    public void EjecutarTurno(Enemigo atacante, Personaje objetivo)
    {
        if (atacante.Vida < atacante.VidaMaxima * 0.35)
        {
            Console.WriteLine($"💚 {atacante.Nombre} concentra energía y se cura.");
            atacante.Curar(15);
        }
        else
        {
            atacante.Atacar(objetivo);
        }
    }
}
```

**¿Qué hace este patrón?** Saca el algoritmo de decisión de la clase `Enemigo` y lo convierte en piezas enchufables (`EstrategiaAgresiva`, `EstrategiaTactica`). Así un `Enemigo` recibe su `IEstrategiaCombate` por constructor (**Inyección de Dependencias**) y puede cambiar de táctica en mitad de una pelea (como un jefe entrando en "Fase 2") sin llenar `Enemigo` de `if/switch`.

---

## 3. Patrón Factory: Creación Centralizada de Enemigos

Crear enemigos manualmente por todo el código (`new Enemigo("Goblin", 40, 8, 15, ...)`) duplica valores de balance y hace difícil escalar la dificultad por nivel.

El patrón **[Factory](# "Patrón creacional que centraliza la construcción de objetos complejos ocultando sus detalles al resto del código")** centraliza la creación de objetos complejos:

```csharp
public static class FabricaEnemigos
{
    public static Enemigo CrearParaNivel(int nivelSala)
    {
        return nivelSala switch
        {
            1 => new Enemigo("Goblin Saqueador", vida: 45, ataque: 9, xp: 30, oro: 15),
            2 => new Enemigo("Orco Guerrero", vida: 75, ataque: 14, xp: 55, oro: 30),
            3 => new Enemigo("Caballero Maldito", vida: 110, ataque: 18, xp: 90, oro: 50),
            _ => new Enemigo("Dragón de Ébano", vida: 160, ataque: 24, xp: 200, oro: 120)
        };
    }
}
```

**¿Qué hace esta fábrica?**
- El menú principal solo pide `FabricaEnemigos.CrearParaNivel(sala)` sin saber cuánta vida, ataque o recompensa lleva cada monstruo.
- Si mañana quieres ajustar la dificultad del juego, solo modificas este archivo en lugar de buscar `new Enemigo(...)` por todo el proyecto.
- El `switch expression` (`nivelSala switch { ... }`) garantiza que cualquier número de sala devuelva siempre un `Enemigo` válido.

---

## 4. Arquitectura de un RPG de Consola Limpio

Cuando todas las piezas encajan, la estructura de tu proyecto se ve así:

```text
Program.cs / RpgVentana (Interfaz CLI o GUI WinForms)
   │
   ├──► FabricaEnemigos (Factory) ──► Enemigo
   │
   ├──► Personaje (Abstracta) ──► Guerrero / Mago / Arquero
   │       └── Inventario<Item> (Genérico + Composición)
   │             ├── Arma : Item
   │             ├── Armadura : Item
   │             └── Pocion : Item, IUsable
   │
   ├──► MotorCombate (Turnos + Eventos) ──► AnimadorConsola (UI/)
   │
   └──► RepositorioPartidas (Data/ — SQLite)
```

Cada carpeta tiene un propósito claro:
- `Interfaces/` — Contratos (`ICombate`, `IUsable`)
- `Models/` — Entidades del dominio (`Personaje`, `Guerrero`, `Mago`, `Arquero`, `Enemigo`, `Inventario`)
- `Items/` — Objetos y equipamiento (`Item`, `Arma`, `Armadura`, `Pocion`)
- `Engine/` — Orquestación del juego (`MotorCombate`, `MotorPvp`, `FabricaEnemigos`, `CompiladorRetosRoslyn`)
- `Multiplayer/` — DTO `HeroeSnapshot` y transporte LAN TCP/UDP (`Nivel 12`)
- `Data/` — Persistencia SQLite (`RepositorioPartidas`, Nivel 9)
- `UI/` — Gráficos monocromos, duelos 1v1 y taller (`AnimadorConsola`, `ArenaPvpConsola`, `TallerRetosConsola`)
- `Program.cs` (y `ejercicio-final-ventana/`) — Interfaz de usuario (Consola o WinForms, Nivel 10)
- `tests/` — Pruebas automáticas con `xUnit` (`Nivel 11`)

---

## 🏆 ¡A Seguir con las Capas Finales o el Proyecto!

Ya dominas los pilares de la POO en C# — desde tu primera clase hasta genéricos, eventos, SOLID y patrones de diseño. Puedes continuar con las capas aplicadas (gráficos en consola, SQLite, modo ventana, testing con `xUnit` y duelos 1v1 LAN) o empezar directo los retos en **"Las Crónicas de C#"**:

➡️ **[Ir al Ejercicio Final: INSTRUCCIONES.md](../ejercicio-final/INSTRUCCIONES.md)**

---

⬅️ [Nivel 6 — Genéricos, Colecciones y Eventos](06-colecciones-genericos-y-eventos.md) | ➡️ **Siguiente:** [Nivel 8 — Gráficos y Animaciones en Consola](08-graficos-y-animaciones-consola.md)
