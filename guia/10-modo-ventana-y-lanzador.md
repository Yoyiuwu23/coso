# 🪟 Nivel 10: Modo Ventana (WinForms) y Lanzador Gráfico

> **Objetivo:** Transformar el RPG de consola en una aplicación visual de Windows usando [WinForms](# "Framework gráfico nativo de .NET para crear ventanas, botones y formularios en Windows"), entendiendo cómo reutilizar la lógica existente sin duplicar código y evitando los errores clásicos al pasar de consola a interfaz gráfica.

---

## 1. El Cambio de Chip: Consola vs. Ventana (Sin `while` Principal)

En consola (`Program.cs` de `RpgConsola`), **tú controlas el reloj**: un bucle `while` pregunta qué quieres hacer, se detiene en `Console.ReadLine()` y avanza paso a paso.

En una ventana de escritorio ocurre lo contrario — programación [dirigida por eventos](# "Tu código no pregunta en bucle; espera en reposo a que Windows le avise de un clic, tecla o tick de reloj"):

```text
CONSOLA (secuencial)                   VENTANA / WINFORMS (reactiva)
────────────────────                   ─────────────────────────────
while (jugando) {                      Application.Run(new FormLanzador());
  MostrarMenu();                              │
  var op = Console.ReadLine();  ◀── bloquea   ▼  (Windows toma el control)
  Ejecutar(op);                        [En reposo esperando eventos...]
}                                        ├── Click en _btnAtacar ──▶ EjecutarTurno()
                                         ├── Tick del Timer     ──▶ SiguienteFrame()
                                         └── Cierre de ventana  ──▶ OnFormClosing()
```

> [!IMPORTANT]
> **Regla de oro al migrar a GUI:** Nunca pongas `Console.ReadLine()` ni bucles infinitos dentro de un `Form`. Si un clic tarda más de unos milisegundos o espera entrada bloqueante, Windows cree que la app se colgó y muestra *"No responde"*.

### El punto de entrada obligatorio (`Program.cs`)

Todo proyecto WinForms arranca con dos piezas que parecen mágicas, pero tienen un motivo concreto:

```csharp
[STAThread]
private static void Main(string[] args)
{
    ApplicationConfiguration.Initialize();
    Application.Run(new FormLanzador(repositorio, rutaDb));
}
```

* **`[STAThread]`:** Indica a Windows que el hilo principal usa [Single-Threaded Apartment](# "Modelo de subprocesos requerido por controles visuales de Windows, portapapeles y diálogos de archivo"). Si lo borras, la app puede compilar, pero lanzará excepciones al abrir diálogos del sistema.
* **`ApplicationConfiguration.Initialize()`:** Configura fuentes modernas y escalado [DPI](# "Dots Per Inch: adapta el tamaño de texto y controles en pantallas de alta resolución") antes de crear cualquier ventana. Debe ejecutarse **antes** de instanciar tu primer `Form`.

---

## 2. Reutilizar el Juego Sin Copiar Archivos (`RpgVentana.csproj`)

No necesitas copiar `Personaje.cs`, `Combate.cs` ni `RepositorioPartidas.cs` a una carpeta nueva. Basta con que el proyecto gráfico apunte al proyecto original mediante `<ProjectReference>`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\ejercicio-final\RpgConsola.csproj" />
  </ItemGroup>
</Project>
```

| Propiedad | Qué cambia en la práctica | Si te olvidas de ponerla... |
| :--- | :--- | :--- |
| `WinExe` | Abre la ventana **sin** consola negra detrás. | Aparece una ventana de `cmd` vacía cada vez que abres el juego. |
| `net8.0-windows` | Habilita las APIs visuales del escritorio Windows. | No existen `Form`, `Button`, `Timer` ni `Label`. |
| `UseWindowsForms` | Activa las clases de WinForms en el proyecto. | `using System.Windows.Forms;` da error de compilación. |
| `EnableWindowsTargeting` | Permite compilar proyectos `-windows` desde cualquier entorno .NET. | Falla el build si compilas fuera de un host Windows estándar. |
| `ProjectReference` | Expone todo tu dominio (`Personaje`, `AnimadorConsola`, SQLite) a la ventana. | Tendrías que duplicar clases y mantener dos copias del RPG. |

---

## 3. Posicionar Controles Sin Romper la Pantalla (`ClientSize` y `Bounds`)

En este proyecto construimos las ventanas por código limpio en C# (sin depender del diseñador visual). Para no amontonar botones ni dejarlos fuera de pantalla, piensa en **coordenadas desde la esquina superior izquierda**:

```text
(0, 0) ─────────────────────────────────────────── X+ (ClientSize.Width)
  │   ┌─────────────────────────────────────┐
  │   │ Label / Cuadro ASCII                │  Bounds = new Rectangle(x, y, ancho, alto)
  │   │ Location = (16, 16), Size = (460, 180)
  │   └─────────────────────────────────────┘
  │   ┌──────────────┐  ┌──────────────┐
  │   │  _btnAtacar  │  │  _btnCurar   │       ◀── Separación mínima de 8–12 px
  │   └──────────────┘  └──────────────┘           para evitar clics accidentales
  ▼
  Y+ (ClientSize.Height)
```

Dos detalles sutiles que evitan el 90% de los problemas de diseño:

1. **Usa `ClientSize`, no `Size` para calcular espacios:** `Size` incluye la barra de título y los bordes de Windows; `ClientSize` mide exactamente el área útil interior donde caben tus controles.
2. **Instanciar no es mostrar (`Controls.Add`):** Si creas `new Button()` pero olvidas agregarlo al formulario con `Controls.Add(...)` o `Controls.AddRange(...)`, el botón existe en memoria pero **jamás aparece en pantalla**.

```csharp
public sealed class FormEjemplo : Form
{
    private readonly Label _lblEstado;
    private readonly Button _btnAtacar;

    public FormEjemplo()
    {
        Text = "Combate RPG";
        ClientSize = new Size(440, 200);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; // Evita que el usuario deforme posiciones fijas
        StartPosition = FormStartPosition.CenterScreen;

        _lblEstado = new Label
        {
            Text = "HP: 100/100",
            Bounds = new Rectangle(20, 20, 400, 30)
        };

        _btnAtacar = new Button
        {
            Text = "⚔️ Atacar",
            Bounds = new Rectangle(20, 70, 140, 36)
        };
        _btnAtacar.Click += (_, _) => _lblEstado.Text = "¡Golpe conectado!";

        Controls.AddRange(new Control[] { _lblEstado, _btnAtacar });
    }
}
```

> [!TIP]
> **¿Por qué ves `MaximizeBox = false` y `FormBorderStyle.FixedDialog`?** Cuando defines coordenadas manuales (`Bounds`), impedir que redimensionen la ventana mantiene todo alineado sin necesidad de configurar anclajes complejos (`Anchor`/`Dock`) desde el día uno.

---

## 4. El Patrón "Una Sola Fuente de Verdad" (`ActualizarVista`)

El error más común en interfaces gráficas es actualizar un texto o botón suelto después de cada acción: tarde o temprano olvidas reactivar un botón después de curar, o una barra queda mostrando el HP anterior.

En [`FormJuego.cs`](../ejercicio-final-ventana/FormJuego.cs) usamos un único método `ActualizarVista()` que **recalcula toda la pantalla a partir del estado real del modelo**:

```csharp
private void ActualizarVista()
{
    bool enCombate = _enemigoActual is not null && _enemigoActual.EstaVivo && _heroe.EstaVivo;

    // 1. Protege ProgressBar contra máximos en 0 o valores negativos
    _pbVidaHeroe.Maximum = Math.Max(1, _heroe.VidaMaxima);
    _pbVidaHeroe.Value = Math.Clamp(_heroe.Vida, 0, _pbVidaHeroe.Maximum);

    // 2. Activa o desactiva acciones según el estado real del juego
    _btnAtacar.Enabled = enCombate;
    _btnExplorar.Enabled = !enCombate && _heroe.EstaVivo;
    _btnTienda.Enabled = !enCombate && _heroe.EstaVivo;
}
```

**¿Por qué este patrón evita fallos silenciosos?**
* **`ProgressBar.Value` lanza excepción si te pasas del rango:** Si el héroe recibe daño y `Vida` baja momentáneamente de 0, o un máximo vale 0, `Math.Clamp` y `Math.Max(1, ...)` evitan que la ventana se cierre con `ArgumentOutOfRangeException`.
* **Cero botones contradictorios:** Nunca puedes pulsar *"Explorar"* en mitad de un combate ni *"Atacar"* sin enemigo, porque `enCombate` manda sobre todos los controles a la vez.

---

## 5. Diálogos Modales (`ShowDialog`, `using var` y `DialogResult`)

Cuando necesitas que el jugador elija una partida (`FormInicioPartida`) o compre en la tienda (`FormTienda`) antes de continuar, debes abrir una ventana [modal](# "Ventana que bloquea la ventana padre hasta que el usuario responde y la cierra"):

```csharp
using var selector = new FormInicioPartida(_repositorio);
if (selector.ShowDialog(this) != DialogResult.OK || selector.PartidaSeleccionada is null)
{
    return; // El jugador cerró con la X o pulsó Cancelar
}

PartidaCargada partida = selector.PartidaSeleccionada;
```

Tres reglas sutiles que evitan fugas de memoria y flujos rotos:

1. **Usa `using var` con `ShowDialog()`:** A diferencia de `Show()`, un formulario abierto con `ShowDialog()` **no se libera automáticamente** al cerrarse, precisamente para que puedas leer propiedades como `selector.PartidaSeleccionada` o `tienda.HuboCambios` justo después. El `using` garantiza su liberación (`Dispose`) al salir del bloque.
2. **Pasa `this` como dueño (`ShowDialog(this)`):** Centra el diálogo sobre la ventana principal y evita que el diálogo se pierda detrás si el usuario cambia de ventana con `Alt+Tab`.
3. **Nunca asumas que cerraron con "Aceptar":** Siempre valida `DialogResult.OK` y comprueba `is not null`; cerrar con la `X` devuelve `DialogResult.Cancel`.

---

## 6. Animaciones Fluidas Sin Congelar la Ventana (`Timer` vs `Thread.Sleep`)

En consola podíamos usar `Thread.Sleep(90)` entre cuadro y cuadro porque no había botones ni ratón que atender. En WinForms, **`Thread.Sleep` congela el hilo de interfaz**: Windows deja de repintar cuadros, los botones ignoran clics y solo ves el último frame de golpe.

La solución correcta usa [`System.Windows.Forms.Timer`](# "Temporizador integrado en el bucle de mensajes de Windows: dispara el evento Tick sin bloquear la ventana"):

```csharp
private readonly System.Windows.Forms.Timer _timerAnimacion = new() { Interval = 95 };
private List<string[]>? _framesPendientes;
private int _indiceFrame;

private void IniciarAnimacion(List<string[]> frames)
{
    _timerAnimacion.Stop();
    _framesPendientes = frames;
    _indiceFrame = 0;
    _timerAnimacion.Start();
}

private void TimerAnimacion_Tick(object? sender, EventArgs e)
{
    if (_framesPendientes is null || _indiceFrame >= _framesPendientes.Count)
    {
        _timerAnimacion.Stop();
        _framesPendientes = null;
        ActualizarVista();
        return;
    }

    _lblVisorArena.Text = string.Join("\n", _framesPendientes[_indiceFrame++]);
}
```

Además, sobrescribe `OnFormClosing` para detener y liberar el temporizador si el jugador cierra la ventana a mitad de una animación:

```csharp
protected override void OnFormClosing(FormClosingEventArgs e)
{
    _timerAnimacion.Stop();
    _timerAnimacion.Dispose();
    base.OnFormClosing(e);
}
```

---

## 7. El Lanzador Gráfico y la Ejecución Sin Terminal

Para que cualquiera pueda abrir el juego con **doble clic** sin tocar una terminal, la arquitectura conecta un script silencioso con un menú lanzador:

```text
Jugar RPG.lnk / ejecutables/Jugar.vbs (doble clic sin consola)
   └── ejecuta silenciosamente RpgVentana.exe
          │
          ▼
    FormLanzador (elige la experiencia)
     ├── 🪟 Modo Ventana ──▶ Abre FormInicioPartida ──▶ FormJuego
     ├── 🖥️ Modo Consola ──▶ Abre cmd.exe /k con dotnet run --project ejercicio-final
     ├── 🧪 Ejecutar Tests ─▶ Abre cmd.exe /k con dotnet test
     └── 📖 Abrir Guía    ──▶ Abre FormVisorGuia (visor Markdown HTML integrado sin editor externo)
```

* **¿Por qué [`ejecutables/Jugar.vbs`](../ejecutables/Jugar.vbs) y no solo [`ejecutables/Jugar.bat`](../ejecutables/Jugar.bat)?** Un archivo `.bat` siempre parpadea o deja abierta una consola negra detrás. `Jugar.vbs` usa `WScript.Shell.Run(..., 0, False)` con ventana oculta (`0`) para invocar el lanzador compilado o `dotnet run` directamente sin terminal visible, mientras en la raíz queda únicamente el acceso directo `Jugar RPG.lnk`.
* **Base de datos compartida (`--db`):** Tanto consola como ventana apuntan al mismo archivo `ejercicio-final/bd/rpg_guardado.db` por defecto (o mediante `--db`). Si creas un héroe en ventana y luego abres consola, tu partida y tus objetos siguen ahí.
* **Guardado automático seguro:** Al comprar/vender en la tienda, descansar, terminar un combate o usar **"Guardar y Salir"**, el método `GuardarProgreso()` de `FormJuego` llama a `_repositorio.GuardarPartida(...)` para persistir el estado en SQLite sin depender de la consola.

---

## 🛠️ Guía Rápida de Diagnóstico (Errores Típicos en WinForms)

| Síntoma en pantalla | Causa habitual | Solución rápida |
| :--- | :--- | :--- |
| Creaste un botón o etiqueta, pero **no se ve** | Faltó `Controls.Add(...)` o sus coordenadas `Bounds` caen fuera de `ClientSize` | Agrega el control a `Controls` y revisa `x + width <= ClientSize.Width` |
| La ventana se congela al animar o esperar | Usaste `Thread.Sleep(...)` o un `while` bloqueante en un clic | Reemplázalo por `System.Windows.Forms.Timer` con `Tick` |
| Error `ArgumentOutOfRangeException` en `ProgressBar` | Asignaste un `Value` menor que `0` o mayor que `Maximum` | Usa `Math.Clamp(valor, 0, pb.Maximum)` dentro de `ActualizarVista()` |
| El juego abre pero aparece una **consola negra** atrás | `<OutputType>` está en `Exe` en lugar de `WinExe` | Cambia a `<OutputType>WinExe</OutputType>` en el `.csproj` |
| El diálogo devuelve datos vacíos o nulos | Cerraron con la `X` (`Cancel`) o no revisaste `DialogResult.OK` | Verifica `ShowDialog(this) == DialogResult.OK` antes de leer propiedades |

---

## 🧪 Mini-Reto del Nivel 10

Abre [`ejercicio-final-ventana/FormJuego.cs`](../ejercicio-final-ventana/FormJuego.cs) y agrega **atajos de teclado** al estilo clásico de RPG: que pulsar la tecla `R` repita la última animación y pulsar `A` ejecute un ataque normal cuando estés en combate.

> **Pista:** Activa `KeyPreview = true` en el constructor de `FormJuego` (sin eso, los botones capturan las teclas antes que la ventana) y suscríbete al evento `KeyDown` llamando a `RepetirUltimaAnimacion()` o `EjecutarAccionCombate("1")` según `e.KeyCode`.

---

## 📌 Resumen

* Una GUI funciona **por eventos**, nunca con un bucle `while` + `Console.ReadLine()`, y necesita `[STAThread]` en `Main`.
* `<ProjectReference>` permite compartir dominio, enemigos, animaciones ASCII y SQLite sin duplicar una sola línea de lógica.
* Centralizar la UI en `ActualizarVista()`, usar `using var` con `ShowDialog(this)` y animar con `Timer` previene la mayoría de los fallos en escritorio.

---

⬅️ [Nivel 9 — Persistencia con SQLite](09-persistencia-sqlite.md) | ➡️ [Nivel 11 — Testing y Depuración](11-testing-y-depuracion.md)
