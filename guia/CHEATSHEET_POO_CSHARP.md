# ⚡ Cheat Sheet: Referencia Rápida de POO y C#

Guía condensada de una sola página para consultar rápidamente mientras resuelves los retos.

---

## 1. Palabras Clave de POO

| Palabra clave | Qué hace | Ejemplo rápido |
| :--- | :--- | :--- |
| `class` | Define un molde por referencia | `public class Guerrero { ... }` |
| `abstract` | Clase o método incompleto obligatorio para subclases | `public abstract class Personaje` |
| `virtual` | Método con implementación base que las hijas pueden sobrescribir | `public virtual int Atacar(...)` |
| `override` | Reemplaza un método `virtual` o `abstract` del padre | `public override void Atacar(...)` |
| `base` | Invoca al constructor o método de la clase padre | `base(nombre, 130, 16)` |
| `sealed` | Impide que otra clase herede de esta clase | `public sealed class JefeFinal` |
| `interface` | Contrato de métodos/propiedades sin implementación de estado | `public interface IUsable` |
| `static` | Pertenece a la clase completa, no a una instancia | `Monstruo.TotalCreados` |
| `enum` | Conjunto cerrado de constantes con nombre | `enum Rareza { Comun, Raro }` |
| `record` | Tipo inmutable ideal para datos/DTOs con igualdad automática | `record ResumenPartida(...)` |

---

## 2. Modificadores de Acceso y Propiedades

| Modificador | Quién puede acceder |
| :--- | :--- |
| `public` | Todo el programa y proyectos externos |
| `internal` | Solo dentro del mismo proyecto (`.csproj`) |
| `protected` | La clase actual y sus clases hijas |
| `private` | Solo la clase actual |
| `private set` | Cualquiera lee, solo la propia clase modifica |
| `init` | Solo modificable al construir el objeto (`new Obj { Prop = ... }`) |

---

## 3. Operadores Modernos y Nulos

```csharp
Arma? arma = null;                           // "?" indica que puede valer null
int extra = arma?.DanioExtra ?? 0;           // "?." evita error si es null; "??" da valor por defecto
titulo ??= "Aventurero";                     // "??=" asigna solo si era null
string msg = vivo ? "En pie" : "Caído";      // Operador ternario
if (item is Armadura arm) { ... }            // Pattern matching con conversión segura
```

---

## 4. Genéricos, LINQ y Eventos Esenciales

```csharp
// Clase genérica con restricción
public class Inventario<T> where T : Item { ... }

// LINQ más usado en colecciones
var armas = objetos.OfType<Arma>();                       // Filtra por tipo
var mejor = armas.OrderByDescending(a => a.DanioExtra).FirstOrDefault();
int total = objetos.Sum(i => i.Precio);                   // Suma propiedad

// Eventos (Patrón Observer)
public event Action<Personaje, Enemigo>? EnemigoDerrotado;
EnemigoDerrotado += (h, e) => Console.WriteLine(h.Nombre);
EnemigoDerrotado?.Invoke(heroe, enemigo);
```

---

## 5. Comandos `dotnet` Más Usados

| Comando | Qué hace |
| :--- | :--- |
| `dotnet --version` | Verifica el SDK instalado |
| `dotnet build` | Compila toda la solución (`GuiaPooRpg.sln`) |
| `dotnet run --project ejercicio-final-ventana` | Abre el Lanzador gráfico (Ventana / Consola / Tests) |
| `dotnet run --project ejercicio-final` | Ejecuta el juego RPG directamente en consola |
| `dotnet test --filter "Categoria!=RetoTODO"` | Ejecuta las pruebas base del motor, SQLite y red LAN |
| `dotnet test --filter "Categoria=RetoTODO"` | Valida cuáles de los 6 retos `TODO` ya resolviste |

---

⬅️ [Nivel 13 — Música 8-Bits y Síntesis WAV](13-audio-8bits-y-sintesis-wav.md) | ➡️ [Soluciones de Referencia](../ejercicio-final/SOLUCION_REFERENCIA.md) | 🏆 [Ejercicio Final](../ejercicio-final/INSTRUCCIONES.md)
