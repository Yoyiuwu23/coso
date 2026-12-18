# 🧯 Guía Rápida: Errores Comunes y Cómo Leer un Stack Trace

> **Objetivo:** Dejar de bloquearse ante los mensajes rojos de C#/.NET aprendiendo a leer en qué línea exacta falló el programa, distinguir errores de compilación de excepciones en ejecución y evitar el clásico `catch` silencioso.

---

## 1. Compilación vs. Ejecución (Dos Momentos Distintos)

Antes de intentar arreglar un fallo, mira **cuándo** ocurrió:

| Momento | Qué pasó | Cómo se ve | Ejemplo típico |
| :--- | :--- | :--- | :--- |
| **Compilación** (`dotnet build`) | El compilador encontró código inválido antes de arrancar | `error CS0103: ... [Archivo.cs(24,15)]` | Nombre mal escrito, falta `;`, tipo equivocado |
| **Ejecución** (`dotnet run` / `test`) | El código compiló bien, pero ocurrió algo imposible al correr | `Unhandled exception. System.NullReferenceException...` | Intentar usar un objeto que vale `null` |

---

## 2. Cómo Leer un Stack Trace en 5 Segundos

Cuando falla algo en ejecución, .NET imprime un [stack trace](# "Historial de llamadas desde la línea donde explotó el programa hacia atrás hasta Main"):

```text
Unhandled exception. System.NullReferenceException: Object reference not set to an instance of an object.
   at RpgConsola.Models.Personaje.Atacar(Personaje objetivo) in c:\...\Personaje.cs:line 64
   at RpgConsola.Engine.MotorCombate.EjecutarTurno(...) in c:\...\MotorCombate.cs:line 41
   at RpgConsola.Program.Main() in c:\...\Program.cs:line 28
```

**Cómo leerlo sin marearse:**
1. **Primera línea:** Dice *qué* falló (`NullReferenceException`: intentaste usar algo que es `null`).
2. **Segunda línea (`at ... Personaje.cs:line 64`):** Es el punto exacto donde explotó. **Empieza siempre mirando la primera línea que apunte a un archivo `.cs` tuyo** (ignora primero las líneas internas de `System.*`).
3. **Líneas de abajo:** Muestran *quién llamó a quién* hasta llegar ahí (`Main` → `EjecutarTurno` → `Atacar`).

---

## 3. Los 6 Errores de Compilación Más Frecuentes

| Código | Qué significa | Causa habitual | Solución rápida |
| :--- | :--- | :--- | :--- |
| `CS0103` | *The name '...' does not exist in the current context* | Variable/método mal escrito o declarado dentro de otro `{ }` | Revisa mayúsculas/minúsculas y el ámbito `{ }` de la variable |
| `CS0246` | *The type or namespace name '...' could not be found* | Falta el `using` arriba o falta `<ProjectReference>` | Agrega `using RpgConsola.Models;` (o `Ctrl+.` en tu editor) |
| `CS1002` | `; expected` | Olvidaste un punto y coma `;` en esa línea o en la anterior | Revisa el final de la línea indicada **y la de arriba** |
| `CS0029` | *Cannot implicitly convert type 'A' to 'B'* | Guardas un `string` en un `int`, o un `double` en un `int` | Usa `int.TryParse`, cast `(int)` o corrige el tipo |
| `CS0161` | *Not all code paths return a value* | Un método que devuelve `int`/`bool` tiene un `if` sin `return` | Asegúrate de devolver valor también cuando el `if` no entra |
| `CS0534` / `CS0535` | *Does not implement inherited abstract member / interface* | Heredaste de `abstract class` o `interface` sin implementar todo | Usa `override` para métodos `abstract` o implementa la interfaz |

---

## 4. Las 5 Excepciones Clásicas en Ejecución (y Cómo Evitarlas)

| Excepción | Cuándo ocurre en el RPG | Cómo prevenirla |
| :--- | :--- | :--- |
| `NullReferenceException` | Accedes a `ArmaEquipada.Nombre` cuando `ArmaEquipada` es `null` | Usa `ArmaEquipada?.Nombre ?? "Sin arma"` o valida `if (x is null)` |
| `ArgumentOutOfRangeException` | Pides `lista[5]` cuando solo hay `2` items, o asignas `ProgressBar.Value` fuera de rango | Revisa `< lista.Count` y usa `Math.Clamp(valor, 0, maximo)` |
| `InvalidOperationException` | Modificas una `List<T>` mientras la recorres con `foreach`, o llamas `.Dequeue()` en cola vacía | Copia con `.ToList()` antes de borrar o usa `Count > 0` / `TryDequeue` |
| `FormatException` | Haces `int.Parse("hola")` cuando el jugador escribe texto por error | Usa siempre `if (int.TryParse(entrada, out int numero))` |
| `SqliteException` | Nombre de tabla/columna distinto al esquema o archivo bloqueado | Revisa `CREATE TABLE` en `RepositorioPartidas` y usa `using` en conexiones |

---

## 5. Cuándo Usar `try/catch` vs. Validar Antes

Un error típico al empezar es envolver todo en `try { ... } catch { }` para "que no se cierre el programa". **Eso oculta el bug y vuelve imposible depurarlo.**

* **Valida antes (NO uses `try/catch`)** para reglas normales o entradas previsibles:
  * `if (int.TryParse(texto, out int opcion))` en lugar de `try { int.Parse(...) }`.
  * `if (indice >= 0 && indice < _objetos.Count)` en lugar de atrapar `ArgumentOutOfRangeException`.
  * `if (_heroe.Oro < precio) return false;` antes de comprar.
* **Sí usa `try/catch` (o `try/finally`)** cuando interactúas con recursos externos que pueden fallar fuera de tu control:
  * Operaciones de **SQLite** o archivos en disco (como `transaction.Rollback()` dentro del `catch` en [`RepositorioPartidas.cs`](../ejercicio-final/Data/RepositorioPartidas.cs)).
  * Lanzar procesos externos (`Process.Start` en [`FormLanzador.cs`](../ejercicio-final-ventana/FormLanzador.cs)) cuando el ejecutable o navegador pueda no existir.

> [!IMPORTANT]
> Si escribes un `catch (Exception ex)`, **registra o muestra `ex.Message`** (o relanza con `throw;` tras hacer `Rollback`). Un bloque `catch { }` vacío es una bomba de tiempo silenciosa.

---

⬅️ [Nivel 13 — Música 8-Bits y Síntesis WAV](13-audio-8bits-y-sintesis-wav.md) | ➡️ **Siguiente:** [Puente a Unity y Godot](PUENTE_UNITY_GODOT.md)
