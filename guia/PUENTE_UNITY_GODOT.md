# 🎮 Puente Práctico: De Este RPG a Unity o Godot con C#

> **Objetivo:** Mostrar cómo cada pieza de POO que construiste en consola y WinForms se traduce **1 a 1** cuando abres un motor comercial como **Unity** o **Godot (.NET)**. No tienes que volver a aprender a programar: solo cambia el adaptador visual del motor.

---

## 1. La Idea Clave: Ya Construiste la Mitad Difícil

En este proyecto separaste el código en dos capas:
* **Dominio puro (`Models/`, `Items/`, `Interfaces/`, `Engine/`):** `Personaje`, `Armadura`, `Inventario<T>`, `FabricaEnemigos`. **No saben nada** de consola ni de botones.
* **Capa de presentación (`Program.cs` o `FormJuego.cs`):** lee clics/teclas, corre un `Timer` y pinta lo que dice el dominio.

En **Unity** y **Godot** ocurre exactamente lo mismo: tu lógica RPG sigue siendo C# puro, y los scripts del motor ([`MonoBehaviour`](# "Clase base de Unity para scripts que se adjuntan a objetos de escena y usan Start() o Update()") o [`Node`](# "Unidad base de escena en Godot; sus hijos como Control o Node2D reaccionan en _Ready() y _Process()")) reemplazan únicamente a `FormJuego`.

---

## 2. Mapa de Equivalencias Directas

| Concepto en este proyecto | Equivalente en **Unity (C#)** | Equivalente en **Godot 4 (.NET / C#)** |
| :--- | :--- | :--- |
| `class FormJuego : Form` | `class CombateUI : MonoBehaviour` | `public partial class CombateUI : Control` |
| Constructor / carga inicial | `Awake()` / `Start()` | `_Ready()` |
| `System.Windows.Forms.Timer` (`Tick`) | `Update()` (con `Time.deltaTime`) | `_Process(double delta)` |
| `Controls.Add` / `_lblStats.Text` | Referencias `[SerializeField] TMP_Text` | `[Export] Label` o `GetNode<Label>(...)` |
| `_btnAtacar.Click += ...` | `btnAtacar.onClick.AddListener(...)` | `btnAtacar.Pressed += ...` |
| `event Action<Enemigo>` en `MotorCombate` | `event Action<Enemigo>` o `UnityEvent` | `[Signal]` o `event Action<Enemigo>` en C# |
| `Personaje`, `Arma`, `Inventario<T>` | **Exactamente las mismas clases C#** (o [ScriptableObject](# "Contenedor de datos reutilizable en Unity ideal para definir fichas de armas, enemigos o ítems sin duplicar instancias") para fichas de datos) | **Exactamente las mismas clases C#** (o `Resource` para fichas de datos) |
| `RepositorioPartidas` (SQLite) | JSON (`Application.persistentDataPath`) o SQLite | JSON (`user://`) o SQLite |

---

## 3. Mismo Dominio en Tres Mundos (Ejemplo Comparado)

Tu clase [`Guerrero`](../ejercicio-final/Models/Guerrero.cs) y `RecibirDanio(int)` **no cambian en absoluto**. Solo cambia la pequeña clase "pegamento" que escucha un clic y actualiza la pantalla:

### En tu WinForms actual (`FormJuego.cs`)
```csharp
private void EjecutarAtaque()
{
    int danio = _heroe.Atacar(_enemigoActual);
    ActualizarVista();
}
```

### En Unity (`MonoBehaviour`)
```csharp
public class CombateController : MonoBehaviour
{
    [SerializeField] private TMP_Text _textoHp;
    private Personaje _heroe = new Guerrero("Aldric");
    private Enemigo _enemigo = FabricaEnemigos.CrearParaSala(1);

    public void OnBotonAtacarClick()
    {
        _heroe.Atacar(_enemigo);
        _textoHp.text = $"HP Enemigo: {_enemigo.Vida}/{_enemigo.VidaMaxima}";
    }
}
```

### En Godot 4 (C#)
```csharp
public partial class CombateController : Node
{
    [Export] private Label _textoHp = null!;
    private Personaje _heroe = new Guerrero("Aldric");
    private Enemigo _enemigo = FabricaEnemigos.CrearParaSala(1);

    public void OnBotonAtacarPressed()
    {
        _heroe.Atacar(_enemigo);
        _textoHp.Text = $"HP Enemigo: {_enemigo.Vida}/{_enemigo.VidaMaxima}";
    }
}
```

---

## 4. Tres Consejos Al Dar el Salto a un Motor

1. **No metas todas tus reglas dentro de `MonoBehaviour` o `Node`:** Si `Personaje`, `Inventario<T>` o fórmulas de combate siguen siendo clases C# normales (sin heredar del motor), podrás probarlas en **1 segundo** con `xUnit` exactamente como en el Nivel 11, sin abrir Unity ni Godot.
2. **En tiempo real manda `delta` / `Time.deltaTime`:** Mientras un RPG por turnos avanza cuando haces clic, un juego en tiempo real mueve animaciones o recargas usando el tiempo transcurrido desde el último cuadro (`velocidad * delta`), para ir igual a 60 FPS que a 144 FPS.
3. **Los eventos de C# siguen siendo tu mejor aliado:** Que el jugador muera o suba de nivel dispara un `event Action`; la barra de vida, el sonido y los logros se suscriben aparte sin acoplar la lógica de combate con la cámara ni los efectos visuales.

---

⬅️ [Errores Comunes y Stack Traces](ERRORES_COMUNES_CSHARP.md) | 🏠 [Volver al Índice General](../README.md)
