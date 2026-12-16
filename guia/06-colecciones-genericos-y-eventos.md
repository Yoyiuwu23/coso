# 🔴 Nivel 6: Genéricos, Colecciones, LINQ y Eventos

> **Objetivo:** Construir un inventario reutilizable con genéricos (`<T>`), filtrar objetos con LINQ y desacoplar la lógica de combate de los mensajes/logros usando **delegados y eventos**.

---

## 1. Colecciones Genéricas Esenciales

En C# prácticamente nunca usamos arreglos fijos (`Item[]`) para inventarios dinámicos. Usamos `System.Collections.Generic`:

- **[`List<T>`](# "Lista de tamaño dinámico que crece automáticamente al usar Add y Remove")**: Lista de tamaño dinámico (mochila del héroe, lista de enemigos en una sala).
- **[`Dictionary<TKey, TValue>`](# "Estructura clave-valor para buscar elementos al instante usando una clave única")**: Acceso instantáneo por clave (bestiario por nombre, tabla de estadísticas).
- **[`Queue<T>`](# "Cola FIFO: el primer elemento que entra es el primero en salir")**: Cola [FIFO](# "First In, First Out: primero en entrar, primero en salir") (orden de turnos en combate).

```csharp
// Lista dinámica que acepta cualquier subclase de Item (PocionCurativa, Arma, etc.)
var mochila = new List<Item>
{
    new PocionCurativa("Poción Menor", 30),
    new Arma("Espada de Acero", 10, Rareza.Raro)
};

// Diccionario que asocia cada nombre de monstruo (string) con su vida base (int)
var bestiario = new Dictionary<string, int>
{
    ["Goblin"] = 35,
    ["Orco"] = 70,
    ["Dragón"] = 250
};
```
**¿Qué hace este fragmento?**
- `mochila` guarda objetos variados en orden de llegada y permite añadir o quitar elementos libremente.
- `bestiario` funciona como una tabla de búsqueda instantánea: escribiendo `bestiario["Orco"]` obtienes `70` al instante sin recorrer toda la colección.

---

## 2. Clases Genéricas con Restricciones (`where`)

¿Qué pasa si quieres un contenedor reutilizable que sirva tanto para un inventario general (`Inventario<Item>`) como para una bolsa exclusiva de pociones (`Inventario<PocionCurativa>`)? Usas **[genéricos](# "Permiten escribir una clase o método con un tipo parámetro <T> que se define al usarlo")**.

Con [`where T : Item`](# "Restricción genérica que obliga a que T sea Item o una de sus subclases") le decimos al compilador que `T` debe ser un `Item` (o cualquier subclase de `Item`), así podemos acceder a `item.Nombre` o `item.Precio` con total seguridad de tipos.

```csharp
// "<T> where T : Item": T es un tipo comodín que obligatoriamente debe ser Item o heredar de Item
public class Inventario<T> where T : Item
{
    private readonly List<T> _objetos = new(); // Lista interna oculta
    public int CapacidadMaxima { get; }

    // Expone la lista solo para lectura (así nadie puede hacer Agregar/Clear saltándose el límite)
    public IReadOnlyList<T> Objetos => _objetos.AsReadOnly();
    public int Cantidad => _objetos.Count;

    public Inventario(int capacidadMaxima = 10)
    {
        CapacidadMaxima = capacidadMaxima;
    }

    public bool Agregar(T objeto)
    {
        if (_objetos.Count >= CapacidadMaxima) // Impide superar la capacidad máxima
            return false;

        _objetos.Add(objeto);
        return true;
    }

    public bool Quitar(T objeto) => _objetos.Remove(objeto); // Devuelve true si lo encontró y quitó

    // Método genérico + LINQ: filtra y devuelve solo los elementos compatibles con TSubtipo
    public IEnumerable<TSubtipo> ObtenerPorTipo<TSubtipo>()
    {
        return _objetos.OfType<TSubtipo>(); // OfType descarta todo lo que no sea TSubtipo
    }
}
```

**¿Qué hace esta clase?** Crea una mochila reutilizable con límite de espacio (`CapacidadMaxima`). Gracias al método `ObtenerPorTipo<TSubtipo>()`, puedes pedirle solo armas (`ObtenerPorTipo<Arma>()`) o solo consumibles (`ObtenerPorTipo<IUsable>()`).

### Uso con LINQ

```csharp
var inventario = new Inventario<Item>(capacidadMaxima: 8);
inventario.Agregar(new Arma("Hacha Rúnica", 14, Rareza.Epico, 90));
inventario.Agregar(new PocionCurativa("Poción Mayor", 60, 35));

// 1. Filtra únicamente los objetos que implementan IUsable y los materializa en una lista
var usables = inventario.ObtenerPorTipo<IUsable>().ToList(); // Contiene solo la Poción Mayor

// 2. Toma todas las Arma, las ordena de mayor a menor DanioExtra y elige la primera (o null si no hay)
var mejorArma = inventario
    .ObtenerPorTipo<Arma>()
    .OrderByDescending(a => a.DanioExtra)
    .FirstOrDefault(); // Devuelve el Hacha Rúnica (+14 ATK)
```

**¿Qué hace esta consulta LINQ?** Encadena tres pasos declarativos sin escribir bucles `foreach` ni variables temporales: **filtrar** (`ObtenerPorTipo`), **ordenar** (`OrderByDescending`) y **tomar el mejor** (`FirstOrDefault`).

---

## 3. Delegados (`Action`, `Func`) y Eventos (`event`)

Un error clásico al crecer un juego es mezclar la lógica de combate con `Console.WriteLine`, sonidos, logros y estadísticas dentro de la misma clase.

Los **[eventos](# "Notificaciones basadas en delegados que permiten a una clase avisar cambios sin conocer a los oyentes")** en C# implementan el patrón **[Observer](# "Patrón donde un emisor publica sucesos y múltiples suscriptores reaccionan de forma desacoplada")** de forma nativa:
- El **[emisor](# "La clase que detecta el suceso y dispara el evento usando Invoke")** (ej. `MotorCombate` o `Personaje`) dispara una notificación cuando ocurre algo importante (*"alguien murió"*, *"hubo golpe crítico"*).
- Los **[suscriptores](# "Clases o lambdas que se enganchan con += para ejecutar acciones cuando ocurre el evento")** (ej. consola, sistema de logros, contador de XP) escuchan el evento y reaccionan **sin que el emisor sepa que existen**.

```csharp
// Suscriptor: reacciona cuando recibe el aviso de que cayó un enemigo
public class SistemaLogros
{
    private int _enemigosDerrotados = 0;

    // Su firma (string, string) coincide con Action<string, string> del evento
    public void AlDerrotarEnemigo(string nombreHeroe, string nombreEnemigo)
    {
        _enemigosDerrotados++; // Lleva la cuenta interna de victorias
        if (_enemigosDerrotados == 1)
            Console.WriteLine($"🏆 LOGRO DESBLOQUEADO: Primera Sangre ({nombreHeroe} venció a {nombreEnemigo})");
        else if (_enemigosDerrotados == 3)
            Console.WriteLine($"🏆 LOGRO DESBLOQUEADO: Cazador de Mazmorras (3 victorias)");
    }
}

// Emisor: anuncia que hubo una victoria, sin conocer qué clases están escuchando
public class Arena
{
    // Evento que envía 2 strings: (nombreHeroe, nombreEnemigo). "?" indica que puede no tener suscriptores
    public event Action<string, string>? EnemigoDerrotado;

    public void RegistrarVictoria(string heroe, string enemigo)
    {
        // "?." verifica si alguien se suscribió con "+="; si hay suscriptores, llama a todos
        EnemigoDerrotado?.Invoke(heroe, enemigo);
    }
}
```

### Conectando emisor y suscriptores

```csharp
var arena = new Arena();
var logros = new SistemaLogros();

// Suscripción 1: conecta el método AlDerrotarEnemigo al evento usando "+="
arena.EnemigoDerrotado += logros.AlDerrotarEnemigo;

// Suscripción 2: conecta una función anónima (lambda) para escribir también una bitácora
arena.EnemigoDerrotado += (h, e) => Console.WriteLine($"📜 [Bitácora] {h} ha derrotado a {e}.");

// Al llamar RegistrarVictoria, se ejecutan AMBOS suscriptores en orden automáticamente
arena.RegistrarVictoria("Aldric", "Goblin");
```

**¿Qué hace este ejemplo?** `Arena` no tiene ni idea de que `SistemaLogros` o la bitácora existen. Al dispararse `EnemigoDerrotado?.Invoke("Aldric", "Goblin")`, primero se desbloquea el logro *"Primera Sangre"* y enseguida se imprime la línea de la bitácora. Si mañana agregas un suscriptor de audio o estadísticas, no necesitas tocar `Arena`.

---

## 4. `IReadOnlyList<T>` para Mantener el Encapsulamiento

Fíjate que en `Inventario<T>` expusimos:

```csharp
public IReadOnlyList<T> Objetos => _objetos.AsReadOnly();
```

Si hubiéramos expuesto directamente `public List<T> Objetos`, cualquiera desde afuera podría llamar `inventario.Objetos.Clear()` o `Add(...)` saltándose el límite de `CapacidadMaxima`. Devolver [`IReadOnlyList<T>`](# "Interfaz de solo lectura: permite recorrer o contar elementos, pero no agregar ni borrar") preserva el encapsulamiento del Nivel 3.

---

## 🧪 Mini-Reto del Nivel 6

Añade a `Inventario<T>` un método `int ValorTotal()` usando LINQ (`.Sum(item => item.Precio)`) y un evento `event Action<T>? ObjetoAgregado` que se dispare cada vez que un objeto entre correctamente en la mochila.

---

## 📌 Resumen

- Los **genéricos (`<T>`)** con restricciones (`where`) permiten crear estructuras reutilizables con seguridad de tipos.
- **LINQ** (`Where`, `OrderByDescending`, `OfType`, `Sum`, `FirstOrDefault`) simplifica búsquedas y filtros sobre colecciones.
- Los **eventos (`event Action<...>`)** desacoplan la lógica central del juego de la interfaz de usuario, logs y logros.

---

⬅️ [Nivel 5 — Interfaces y Composición](05-interfaces-y-composicion.md) | ➡️ **Siguiente:** [Nivel 7 — SOLID y Patrones de Diseño](07-arquitectura-y-patrones-rpg.md)
