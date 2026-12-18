# 🏆 Ejercicio Final: "Las Crónicas de C#" (RPG de POO)

Bienvenido al proyecto integrador de la guía. Aquí aplicarás **todos los niveles de POO en C#** completando un juego de rol interactivo jugable tanto en **Modo Consola** como en **Modo Ventana (WinForms)** mediante el **Lanzador**.

El proyecto **ya compila y se ejecuta desde el primer momento** para que puedas jugar, probar tus cambios y ver cómo cada reto desbloquea nuevas mecánicas reales del RPG (guardando tu progreso automáticamente en SQLite).

---

## 🚀 Cómo Ejecutar el Juego

Tienes varias formas de iniciarlo (todas comparten la misma base de datos SQLite `ejercicio-final/bd/rpg_guardado.db`, e incluyen el modo **Duelo 1v1 PvP Local y LAN WiFi** con tus héroes guardados):

### 1. Con Doble Clic en Windows (Sin Terminal)
- Abre el acceso directo **`Jugar RPG.lnk`** en la carpeta raíz (o **[ejecutables/Jugar.vbs](../ejecutables/Jugar.vbs)**) para abrir de inmediato el **Lanzador gráfico**.
  - Desde el Lanzador puedes elegir **Modo Ventana (GUI)**, **Modo Consola (Terminal)**, **Ejecutar Pruebas (`dotnet test`)** o abrir el **Visor de Guía**.
  - Si modificaste algún archivo `.cs` para resolver un reto, `Jugar.vbs` recompila automáticamente en segundo plano antes de abrir.
- Alternativa: **[ejecutables/Jugar.bat](../ejecutables/Jugar.bat)** abre el ejecutable gráfico y cierra la consola al instante.

### 2. Lanzador y Modo Ventana desde Terminal (en la raíz)
- **Abrir el Lanzador:**
  ```powershell
  dotnet run --project ejercicio-final-ventana
  ```
- **Entrar directo al Modo Ventana (saltando el Lanzador):**
  ```powershell
  dotnet run --project ejercicio-final-ventana -- --ventana
  ```
- **🧩 Resolver retos en vivo por personaje (sin reiniciar):** tanto en Modo Ventana (`🧩 Retos en Vivo`) como en Modo Consola (opción `6`) puedes programar cada `TODO` en vivo. Se compila en memoria con **Roslyn**, se guarda en SQLite únicamente para **tu personaje actual** (`RetosPersonaje`) y queda activo al instante en tu sesión sin afectar a otros personajes ni alterar los `.cs` base.

### 3. Modo Consola Directo
Abre una terminal dentro de `ejercicio-final/` y ejecuta:

```powershell
dotnet run
```
*(Si `dotnet` no se reconoce en la terminal integrada del editor tras instalarlo, consulta la solución rápida del `PATH` en [REQUERIMIENTOS.md](../REQUERIMIENTOS.md)).*

## 🧪 Cómo Validar Tus Retos Automáticamente (`dotnet test`)

Además de probar el juego manualmente, el repositorio incluye un proyecto de pruebas unitarias con **xUnit** (`tests/RpgConsola.Tests`):

- **Validar la base del motor y SQLite (deben pasar siempre en verde):**
  ```powershell
  dotnet test ..\GuiaPooRpg.sln --filter "Categoria!=RetoTODO"
  ```
- **Comprobar qué retos `TODO` te faltan o ya completaste:**
  ```powershell
  dotnet test ..\GuiaPooRpg.sln --filter "Categoria=RetoTODO"
  ```
  *(Al principio los 7 tests de `RetosPendientesTests` fallarán en rojo ❌; conforme resuelvas cada reto `TODO`, irán pasando a verde ✅).*

---

## 🎯 Lista de Retos (`TODO`) por Completar

Resuelve los 6 retos en orden. Cada archivo tiene comentarios `// TODO (RETO X)` indicándote exactamente dónde escribir tu código.

### Reto 1 — [Encapsulamiento](# "Proteger el estado interno con private/protected y validaciones como Math.Clamp") y Subida de Nivel (Niveles 2 y 3)
- **Archivo:** `Models/Personaje.cs`
- **Método:** `protected virtual void SubirDeNivel()`
- **Objetivo:** Cuando el héroe acumule suficiente experiencia tras un combate:
  1. Aumenta `Nivel` en `1`.
  2. Aumenta `VidaMaxima` en `20`.
  3. Aumenta `AtaqueBase` en `4`.
  4. Restaura la `Vida` al máximo (`Vida = VidaMaxima`).
- **Cómo probarlo:** Gana 2 combates y verifica que tu `VidaMaxima` y `ATK` suban y tu vida se cure por completo al pasar a Nivel 2.

---

### Reto 2 — [Herencia y Polimorfismo](# "Cada subclase hereda de Personaje pero define su propia versión de UsarHabilidadEspecial") en Habilidades Especiales (Nivel 4)
Usa `Models/Guerrero.cs` como inspiración y completa las otras dos clases de héroe:

- **Reto 2A — `Models/Mago.cs` (`UsarHabilidadEspecial`):**
  1. La habilidad **"Bola de Fuego"** cuesta `20` de maná (`const int costoMana = 20;`).
  2. Si `Mana < costoMana`, ejecuta un ataque básico (`Atacar(objetivo)`) y devuelve un mensaje avisando que no hay maná suficiente.
  3. Si tiene maná, descuenta `20` de `Mana`, calcula `AtaqueTotal * 2 + 12`, aplica el daño con `objetivo.RecibirDanio(...)` y devuelve el mensaje y daño real.

- **Reto 2B — `Models/Arquero.cs` (`UsarHabilidadEspecial`):**
  1. Usa `_rng.NextDouble() < ProbabilidadCritico` para decidir si es golpe crítico (60% de probabilidad).
  2. Si es crítico: daño = `(int)Math.Round(AtaqueTotal * 2.5)`.
  3. Si no es crítico: daño = `(int)Math.Round(AtaqueTotal * 1.3)`.
  4. Aplica el daño con `objetivo.RecibirDanio(...)` y devuelve un mensaje distinto para crítico vs. normal.

- **Cómo probarlo:** Inicia una partida con **Mago** y otra con **Arquero** y usa la opción `2) Habilidad especial` en combate.

---

### Reto 3 — [Interfaces](# "Contrato IUsable que obliga a Pocion a implementar el método Usar(Personaje)") y Objetos Consumibles (Nivel 5)
- **Archivo:** `Items/Pocion.cs`
- **Método:** `public string Usar(Personaje usuario)` (contrato de `IUsable`)
- **Objetivo:**
  1. Invoca `int curado = usuario.Curar(PuntosCuracion);`.
  2. Devuelve un mensaje claro indicando el nombre del usuario, la poción y los puntos curados (ej.: `$"🧪 {usuario.Nombre} bebe {Nombre} y recupera {curado} HP."`).
- **Cómo probarlo:** Recibe algo de daño en combate y bebe una poción desde el inventario eligiendo su número `[1-N]` (o seleccionándola en Modo Ventana); para usar la acción rápida `[U]` o la opción `3` en combate, completa también el Reto 4A.

---

### Reto 4 — [Genéricos](# "Inventario<T> reutilizable con restricción de tipos") y [LINQ](# "Métodos como OfType y Sum para consultar colecciones en una línea") en el Inventario (Nivel 6)
- **Archivo:** `Models/Inventario.cs`
- **Reto 4A — `ObtenerPorTipo<TSubtipo>()`:**
  - Usa LINQ sobre `_objetos` para devolver únicamente los elementos compatibles con `TSubtipo` (`_objetos.OfType<TSubtipo>()`).
- **Reto 4B — `ValorTotal()`:**
  - Usa LINQ (`.Sum(...)`) para devolver la suma del `Precio` de todos los objetos en `_objetos`.
- **Cómo probarlo:** Abre el inventario (opción `2` del menú principal). Verás el **Valor total en oro** actualizado y podrás usar la acción rápida de pociones (`U`) tanto desde el inventario como durante el combate (`3) Usar poción`).

---

### Reto 5 — [Eventos](# "Notificaciones con event Action que avisan a Program.cs sin acoplar el motor") y Sistema de Logros (Niveles 6 y 7)
- **Archivo:** `Engine/MotorCombate.cs`
- **Método:** `EjecutarCombate(...)`
- **Objetivo:** Al derrotar a un enemigo, dispara el evento `EnemigoDerrotado` pasando `(heroe, enemigo)` de forma segura con `?.Invoke(...)`.
  *(Nota: mientras no completes este reto, verás que el compilador te avisa con la advertencia `CS0067` de que el evento no se está usando, ¡y los logros en `Program.cs` nunca se disparan!)*
- **Cómo probarlo:** Vence al primer enemigo (Goblin) y verifica que aparezca en consola `🏆 [LOGRO DESBLOQUEADO] Primera Sangre` y que el contador `Victorias registradas` aumente.

---

### Reto 6 — Sistema de Armaduras y [Forja Porcentual](# "Aumenta ReduccionPorcentaje con Math.Clamp hasta un máximo de 0.75 (75%)") (Niveles 3 y 5)
- **Archivo:** `Items/Armadura.cs`
- **Contexto:** Tu héroe ya soporta equipar una `Armadura? ArmaduraEquipada` que reduce el daño recibido en porcentaje (`AplicarReduccion`, con tope entre `5%` y `75%` mediante `Math.Clamp`). Además puedes encontrar armaduras como botín o comprarlas en la tienda y equiparlas desde el inventario con `[A]`.
- **Método a completar:** `public bool Mejorar(double incrementoPorcentaje)`
- **Objetivo:** Permitir reforzar la armadura equipada desde la opción `6` de la tienda (`+5%` por 30 de oro):
  1. Si `incrementoPorcentaje <= 0` o `ReduccionPorcentaje >= ReduccionMaxima`, devuelve `false`.
  2. Guarda el valor anterior de `ReduccionPorcentaje` y súmale `incrementoPorcentaje` (el setter con `Math.Clamp` impedirá pasar de `0.75`).
  3. Devuelve `true` si `ReduccionPorcentaje > valorAnterior`.
- **Cómo probarlo:** Reúne `30` de oro, entra a la tienda (`3`) y elige `6) Forjar armadura equipada (+5% red.)`. Verifica que tu estado (`DEF:`) suba de `-8%` a `-13%`.

---

## 🌟 Retos Bonus (Opcional — Nivel Maestro)

Si ya terminaste los 6 retos y derrotaste al **Dragón de Ébano** de la Sala 4, intenta extender tu juego aplicando SOLID:

1. **Nueva Clase Jugable (`Paladin : Personaje`):** Hereda de `Personaje`, añade una habilidad especial que haga daño *y* se cure a sí mismo, y añádelo al menú de selección en `Program.cs` (o créalo ya mismo dentro del juego usando el comando `/crear Paladin Uther` en la pantalla de selección de héroe; si luego creas `Models/Paladin.cs`, el comando lo detectará automáticamente por reflexión). (Principio Open/Closed).
2. **Nueva Estrategia de IA (`EstrategiaBerserker : IEstrategiaEnemigo`):** Cuando la vida del enemigo baje del 50%, ataca dos veces seguidas. Asígnasela al Dragón en `FabricaEnemigos.cs`. (Patrón Strategy).
3. **Exportar Hoja de Personaje o Estadísticas SQLite:** Agrega un método en `RepositorioPartidas.cs` que consulte con `GROUP BY` el resumen de partidas por clase o exporte la ficha del héroe a JSON con `System.Text.Json`.

---

## 🔍 ¿Atascado o Quieres Comparar tu Código?

Una vez que hayas intentado resolver los retos por tu cuenta, puedes revisar las soluciones comentadas en:

➡️ [SOLUCION_REFERENCIA.md](SOLUCION_REFERENCIA.md)

---

⬅️ [Nivel 13 — Música 8-Bits y Síntesis WAV](../guia/13-audio-8bits-y-sintesis-wav.md) | 🏠 [Volver al índice](../README.md)
