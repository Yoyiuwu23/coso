# 🎨 Nivel 8: Gráficos Pixelados y Animaciones Monocromas en Consola

> **Objetivo:** Construir un componente visual estilo retro (sin colores y sin librerías externas) usando bloques Unicode, [búferes de caracteres](# "Arreglo temporal char[] donde dibujas la escena completa antes de imprimirla en pantalla") y [eventos](# "Suscripción desacoplada a las acciones del MotorCombate para no mezclar lógica con dibujos") para dar vida a tu RPG en la terminal.

---

## 1. ¿Cómo se dibuja "Pixel Art" sin Color en Terminal?

Una terminal muestra texto en una cuadrícula fija de filas y columnas. Usando caracteres de bloque Unicode, cada celda actúa como un píxel o medio píxel monocromo:

| Carácter | Nombre | Uso en sprites RPG |
| :---: | :--- | :--- |
| `█` | Bloque completo | Cuerpo sólido, armadura, espada |
| `▀` / `▄` | Medio bloque superior / inferior | Duplicar resolución vertical (2 "píxeles" por línea) |
| `▐` / `▌` | Medio bloque derecho / izquierdo | Contornos finos, escudos, capas |
| `▓` `▒` `░` | Sombreado denso / medio / ligero | Efectos de fuego, polvo, parpadeo al recibir daño y desvanecimiento |

```csharp
// Un sprite es simplemente un arreglo de líneas (string[]) del mismo ancho y alto
private static readonly string[] SpriteGuerrero =
{
    @"   ▄████▄      ",
    @"  ▐█▀  ▀█▌  /| ",
    @"  ▄██████▄ / | ",
    @" ▐▌██████▐▌==╪═",
    @"   ██  ██    | ",
    @"  ▄██  ██▄     "
};
```
**¿Qué hace este bloque?** Guarda un dibujo fijo de 15 columnas × 6 filas en memoria usando `@"..."` para que barras como `\` no se interpreten como caracteres especiales.

---

## 2. Cómo Animar Sin Parpadeo ([Double Buffering](# "Componer todo el cuadro en memoria antes de pintarlo para evitar parpadeos") en Consola)

Si llamas `Console.Clear()` entre cuadro y cuadro, la terminal parpadea de forma molesta. La técnica correcta tiene **3 pasos**:

1. **Reservar el espacio primero** imprimiendo líneas vacías (si la terminal hace *scroll* al llegar al final, lo hace *antes* de animar y no desalinea el cursor).
2. **Ocultar el cursor** (`Console.CursorVisible = false`) y **volver a la fila inicial** con `Console.SetCursorPosition(0, topInicial)` para sobreescribir los mismos renglones.
3. **Pausar brevemente** (`Thread.Sleep(85)`) entre cuadros para lograr ~12 cuadros por segundo (FPS).

```csharp
// 1. Si la salida está redirigida (ej. pruebas automáticas o archivos), no movemos el cursor
if (Console.IsOutputRedirected)
{
    ImprimirCuadroUnico(frames[0], titulo);
    return;
}

// 2. Reserva las líneas necesarias ANTES del bucle para evitar errores por scroll
int altoCuadro = frames[0].Length + 1;
for (int i = 0; i < altoCuadro; i++)
    Console.WriteLine();

int topInicial = Math.Max(0, Console.CursorTop - altoCuadro);

try
{
    Console.CursorVisible = false; // Oculta el cursor parpadeante mientras dura la animación
    foreach (string[] cuadro in frames)
    {
        Console.SetCursorPosition(0, topInicial); // Vuelve al inicio del recuadro sin borrar pantalla
        foreach (string linea in cuadro)
            Console.WriteLine($"│ {linea} │");

        Thread.Sleep(85); // Pausa breve entre cuadros (85 ms ≈ 12 FPS)
    }
}
finally
{
    Console.CursorVisible = true; // SIEMPRE restaura el cursor al terminar (incluso si hay error)
}
```
**¿Qué hace este código?** Pinta cada [frame](# "Cada imagen individual dentro de una secuencia de animación") exactamente encima del anterior en el mismo bloque de líneas, generando movimiento fluido sin `Console.Clear()`.

---

## 3. Componiendo Escenas con un Búfer de Caracteres (`char[]`)

Para animar un duelo (héroe a la izquierda, proyectil viajando por el centro, enemigo a la derecha), no concatenamos strings a mano en cada frame: creamos un **lienzo en blanco** (`char[]`) de ancho fijo y vamos estampando sprites encima según su desplazamiento `x`:

```csharp
private static void EscribirEnBuffer(char[] buffer, string texto, int inicio)
{
    for (int i = 0; i < texto.Length; i++)
    {
        int idx = inicio + i;
        // Solo sobrescribe si está dentro del lienzo y el carácter no es espacio ("transparente")
        if (idx >= 0 && idx < buffer.Length && texto[i] != ' ')
            buffer[idx] = texto[i];
    }
}
```
**¿Qué hace este método?** Trata los espacios `' '` como **píxeles transparentes**: así un proyectil (`═══►`) puede pasar cerca del sprite sin borrarle partes con espacios en blanco.

---

## 4. Arquitectura Limpia: Separar la UI de la Lógica del Juego

Como aprendiste en el [Nivel 1](01-planificacion-y-diagramas-rpg.md "Separación de responsabilidades por capas") y el [Nivel 7](07-arquitectura-y-patrones-rpg.md "SOLID y patrones"), **`MotorCombate` jamás debe dibujar sprites directamente**. En su lugar:

```text
MotorCombate (Engine/)               AnimadorConsola (UI/)
  │                                     ▲
  ├── event HeroeAtaco ────────────────►│ AnimarAtaqueHeroe(...)
  ├── event EnemigoAtaco ──────────────►│ AnimarAtaqueEnemigo(...)
  └── event HeroeCurado ───────────────►│ AnimarCuracion(...)
```

En `Program.cs` conectamos ambos mundos mediante suscripciones (`+=`):

```csharp
var animador = new AnimadorConsola();
var motor = new MotorCombate();

// El motor solo avisa QUÉ ocurrió; el animador decide CÓMO dibujarlo
motor.CombateIniciado += animador.MostrarEscenaCombate;
motor.HeroeAtaco += animador.AnimarAtaqueHeroe;
motor.EnemigoAtaco += animador.AnimarAtaqueEnemigo;
motor.HeroeCurado += animador.AnimarCuracion;
```
**¿Qué ventaja tiene esto?** Si el usuario desactiva las animaciones desde el menú (`animador.Habilitado = false`), o si mañana cambias la consola por una ventana gráfica, `MotorCombate` sigue funcionando igual sin tocar una sola línea.

---

## 5. Dónde Verlo Funcionando en el Proyecto

Revisa la implementación completa en [AnimadorConsola.cs](../ejercicio-final/UI/AnimadorConsola.cs) y pruébalo ejecutando `dotnet run` en `ejercicio-final/`. Podrás activar o desactivar las animaciones en tiempo real desde la opción `5` del menú principal.

---

## 🧪 Mini-Reto del Nivel 8

Agrega un efecto visual nuevo en [AnimadorConsola.cs](../ejercicio-final/UI/AnimadorConsola.cs):
1. Crea un método `AnimarSubidaNivel(Personaje heroe)` con 3 cuadros donde aparezcan chispas ascendentes (`✦` / `▲` / `★`) alrededor del sprite del héroe.
2. Conéctalo en `Program.cs` o `MotorCombate` cuando `subioNivel` sea `true`.

---

## 📌 Resumen

- Los bloques Unicode (`█`, `▓`, `▒`, `░`, `▀`, `▄`) permiten crear **pixel art monocromo** nítido en cualquier terminal.
- `Console.SetCursorPosition` + reserva previa de espacio + `Thread.Sleep` logra **animación sin parpadeo**.
- Conectar `AnimadorConsola` mediante **eventos** mantiene la lógica de combate 100% desacoplada de la representación visual.

---

⬅️ [Nivel 7 — SOLID y Patrones de Diseño](07-arquitectura-y-patrones-rpg.md) | ➡️ **Siguiente:** [Nivel 9 — Persistencia con SQLite](09-persistencia-sqlite.md)
