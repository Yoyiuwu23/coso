# 🧪 Nivel 11: Testing Unitario (`xUnit`) y Depuración

> **Objetivo:** Aprender a verificar automáticamente que tu RPG funciona usando [pruebas unitarias](# "Pequeños programas automáticos que ejecutan un método aislado y comprueban si devolvió el resultado exacto esperado") con **xUnit**, y a usar el depurador paso a paso para encontrar bugs sin llenar tu código de `Console.WriteLine`.

---

## 1. ¿Por Qué Probar con Tests y No Solo Jugando a Mano?

Si modificas la fórmula de armadura o el cálculo de experiencia en la Sala 5, probarlo jugando a mano puede tomarte 3 minutos por intento. Un test unitario ejecuta exactamente esa regla en **milisegundos** y detecta si rompiste otra clase sin darte cuenta.

En este proyecto tienes dos grupos reales dentro de [`tests/RpgConsola.Tests/`](../tests/RpgConsola.Tests):

* [`MotorYPersistenciaTests.cs`](../tests/RpgConsola.Tests/MotorYPersistenciaTests.cs): pruebas base del motor, armaduras y SQLite (siempre en verde).
* [`RetosPendientesTests.cs`](../tests/RpgConsola.Tests/RetosPendientesTests.cs): pruebas marcadas con `[Trait("Categoria", "RetoTODO")]` que validan tus 6 retos de [`INSTRUCCIONES.md`](../ejercicio-final/INSTRUCCIONES.md).

```powershell
dotnet test --filter "Categoria!=RetoTODO"   # Corre solo la base funcional
dotnet test --filter "Categoria=RetoTODO"    # Comprueba qué retos TODO ya pasaste
```

---

## 2. Anatomía de un Test: El Patrón AAA

Casi todo test limpio sigue siempre tres bloques separados visualmente: **Arrange** (preparar datos), **Act** (ejecutar la acción) y **Assert** (comprobar el resultado).

Ejemplo real de [`MotorYPersistenciaTests.cs`](../tests/RpgConsola.Tests/MotorYPersistenciaTests.cs):

```csharp
[Fact]
public void Guerrero_MitigaDanioConArmaduraNaturalYArmaduraEquipada()
{
    // 1. Arrange (prepara el escenario)
    var guerrero = new Guerrero("Thorin");
    guerrero.EquiparArmadura(new Armadura("Cota", 0.25, Rareza.Raro, 40));

    // 2. Act (ejecuta exactamente lo que quieres probar)
    int danioReal = guerrero.RecibirDanio(20);

    // 3. Assert (verifica que no hubo desviaciones)
    Assert.Equal(12, danioReal);
    Assert.Equal(130 - 12, guerrero.Vida);
}
```

### Aserciones más útiles en xUnit

| Método | Qué verifica | Ejemplo práctico |
| :--- | :--- | :--- |
| `Assert.Equal(esperado, real)` | Igualdad exacta (primero siempre va el valor esperado) | `Assert.Equal(40, mago.Mana);` |
| `Assert.True(cond)` / `Assert.False(cond)` | Condiciones booleanas | `Assert.True(victoria);` |
| `Assert.NotNull(obj)` / `Assert.Null(obj)` | Que un objeto exista o sea nulo | `Assert.NotNull(cargada);` |
| `Assert.Contains("texto", cadena)` | Que un mensaje contenga un fragmento | `Assert.Contains("BOLA DE FUEGO", msg);` |
| `Assert.InRange(val, min, max)` | Útil cuando hay aleatoriedad controlada (ej. críticos) | `Assert.InRange(danio, min, max);` |
| `Assert.Single(coleccion)` | Que una lista tenga exactamente 1 elemento | `Assert.Single(inv.ObtenerPorTipo<Arma>());` |

---

## 3. `[Fact]` vs. `[Theory]` (No Repitas el Mismo Test)

* **`[Fact]`:** Prueba un caso único con datos fijos.
* **`[Theory]` + `[InlineData]`:** Ejecuta el **mismo test varias veces** cambiando solo los parámetros de entrada. Ideal para probar límites o distintas salas/porcentajes:

```csharp
[Theory]
[InlineData(0.01, 0.05)] // Se ajusta al mínimo permitido (5%)
[InlineData(0.25, 0.25)] // Valor normal válido
[InlineData(0.99, 0.75)] // Se ajusta al máximo permitido (75%)
public void Armadura_ClampeaPorcentajeSegunLimites(double entrada, double esperado)
{
    var armadura = new Armadura("Prueba", entrada);

    Assert.Equal(esperado, armadura.ReduccionPorcentaje);
}
```

---

## 4. Cómo Testear Código que Normalmente Usa Consola o SQLite

Un error habitual es escribir `Console.ReadLine()` dentro del motor de combate: si lo haces, **no puedes automatizar pruebas** porque el test quedaría congelado esperando que alguien teclee.

Mira cómo lo resolvió este proyecto en dos puntos reales:

1. **Inyectar el lector de acciones (`Func<string?>`):** [`MotorCombate`](../ejercicio-final/Engine/MotorCombate.cs) recibe cómo leer la siguiente jugada. En el juego real pasa `Console.ReadLine`, mientras que el test le pasa una cola fija:
   ```csharp
   var acciones = new Queue<string?>(new[] { "2", "1" });
   bool victoria = motor.EjecutarCombate(guerrero, goblin, () => acciones.Dequeue());
   ```
2. **Base de datos temporal aislada (`IDisposable`):** En los tests de [`RepositorioPartidas`](../ejercicio-final/Data/RepositorioPartidas.cs), cada ejecución crea una ruta única en `Path.GetTempPath()` con `Guid.NewGuid()` y la elimina en `Dispose()` tras llamar a `SqliteConnection.ClearAllPools()`, evitando ensuciar tu `rpg_guardado.db` real.

---

## 5. Depuración Real (*Debugging*) Paso a Paso

Cuando un test o tu RPG falla, leer el resultado de `dotnet test` y usar el depurador ahorra muchísimo tiempo frente a imprimir mensajes por pantalla:

### Leer un fallo de `dotnet test`
```text
Error Message:
 Assert.Equal() Failure: Values differ
 Expected: 115
 Actual:   80
Stack Trace:
 at RpgConsola.Tests.RetosPendientesTests.Reto3_Pocion_... in RetosPendientesTests.cs:line 72
```
* **`Expected: 115` / `Actual: 80`:** Tu código devolvió `80` cuando la regla esperaba `115` (por ejemplo, faltó sumar la curación de la poción).
* **Línea `72`:** Indica el `Assert` exacto que falló.

### Usar Breakpoints en VS Code / Visual Studio / Rider
1. Haz clic en el margen izquierdo junto al número de línea (aparece un punto rojo: un [breakpoint](# "Punto de pausa que detiene el programa justo antes de ejecutar esa línea para inspeccionar variables en vivo")).
2. Ejecuta **Debug Test** (en el icono junto a `[Fact]`) o inicia el proyecto con `F5`.
3. Cuando el programa se pause en amarillo, usa tres teclas esenciales:
   * **`F10` (*Step Over*):** Ejecuta la línea actual y pasa a la siguiente **sin entrar** dentro del método llamado.
   * **`F11` (*Step Into*):** Entra **dentro** del método (por ejemplo, entra a `RecibirDanio(...)` para ver el cálculo línea por línea).
   * **`Shift + F11` (*Step Out*):** Termina el método actual y regresa al código que lo llamó.

> [!TIP]
> Mientras estás pausado en un breakpoint, pasa el ratón sobre cualquier variable o propiedad (`_heroe.Vida`, `armadura`) para ver su valor real en ese instante.

---

## 🧪 Mini-Reto del Nivel 11

Abre [`tests/RpgConsola.Tests/MotorYPersistenciaTests.cs`](../tests/RpgConsola.Tests/MotorYPersistenciaTests.cs) y escribe un test `[Fact]` llamado `Heroe_EquiparArma_AumentaAtaqueTotalSinAcumularArmas` que compruebe:
1. Que al crear un `Guerrero("Kael")`, su `AtaqueTotal` coincide con `AtaqueBase`.
2. Que al llamar a `EquiparArma(new Arma("Hacha", 7))`, `AtaqueTotal` sube a `AtaqueBase + 7`.
3. Que al cambiar a `EquiparArma(new Arma("Espada", 12))`, `AtaqueTotal` pasa a `AtaqueBase + 12` (no acumula el arma anterior).

---

## 📌 Resumen

* Sigue **Arrange → Act → Assert** para escribir pruebas claras y fáciles de leer.
* Usa `[Fact]` para casos puntuales y `[Theory]` + `[InlineData]` para probar varios valores con la misma lógica.
* Desacoplar entrada/salida (`Func<string?>`) permite testear combates enteros sin abrir consola ni UI.
* `F5`, un breakpoint y `F10`/`F11` te muestran exactamente qué pasó dentro de un método en segundos.

---

⬅️ [Nivel 10 — Modo Ventana y Lanzador](10-modo-ventana-y-lanzador.md) | ➡️ **Siguiente:** [Nivel 12 — Multijugador Local y LAN](12-multijugador-local-y-lan.md)
