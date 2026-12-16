# 🟢 Nivel 2: Clases, Objetos, Constructores y Propiedades

> **Objetivo:** Entender qué es una clase y qué es un objeto creando tus primeros héroes de RPG en C#.

---

## 1. ¿Qué es la Programación Orientada a Objetos (POO)?

En un juego de rol hay decenas de elementos: héroes, enemigos, espadas, pociones, cofres. Si intentaras programar todo con variables sueltas (`nombreHeroe1`, `vidaHeroe1`, `vidaHeroe2`...), el código se volvería inmanejable muy rápido.

La **POO** te permite agrupar **datos (estado)** y **acciones (comportamiento)** dentro de moldes llamados **clases**.

- **[Clase (`class`)](# "El molde o plano en código que define qué propiedades y métodos tendrá cada objeto"):** Es la *ficha en blanco* o plano de un concepto (por ejemplo, `Heroe`).
- **[Objeto (instancia)](# "Un ejemplar real creado en memoria a partir de una clase usando 'new'"):** Es un personaje concreto creado a partir de esa clase (por ejemplo, `"Aldric"` con 100 de vida y `"Lyra"` con 85 de vida).

```text
   Clase: Heroe (el molde)
   ┌─────────────────────────┐
   │ Datos: Nombre, Vida, Nv │
   │ Acciones: Atacar()      │
   └────────────┬────────────┘
                │ new Heroe(...)
        ┌───────┴───────┐
        ▼               ▼
  Objeto: aldric   Objeto: lyra
  Nombre: "Aldric" Nombre: "Lyra"
  Vida: 100        Vida: 85
```

---

## 2. Tu primera clase en C#

En C#, los datos expuestos de una clase se definen normalmente mediante **[propiedades](# "Miembros con get/set que exponen datos de forma controlada")** (`{ get; set; }`) y las acciones mediante **[métodos](# "Funciones dentro de una clase que describen qué puede hacer el objeto")**.

```csharp
public class Heroe
{
    public string Nombre { get; set; }
    public int Vida { get; set; }
    public int Ataque { get; set; }
    public int Nivel { get; set; } = 1;

    // Constructor: inicializa el objeto al crearse con "new"
    public Heroe(string nombre, int vida, int ataque)
    {
        this.Nombre = nombre;
        this.Vida = vida;
        this.Ataque = ataque;
    }

    public void Presentarse()
    {
        Console.WriteLine($"Soy {Nombre} (Nv.{Nivel}) | HP: {Vida} | ATK: {Ataque}");
    }

    public void Atacar(Heroe objetivo)
    {
        objetivo.Vida -= Ataque;
        Console.WriteLine($"{Nombre} ataca a {objetivo.Nombre} causando {Ataque} de daño.");
    }
}
```

**¿Qué hace esta clase?** Define el plano de un `Heroe` con 4 datos (`Nombre`, `Vida`, `Ataque`, `Nivel`), un constructor que obliga a darle nombre, vida y ataque al nacer, y dos acciones (`Presentarse` y `Atacar`).

### Creando y usando objetos

```csharp
Heroe aldric = new Heroe("Aldric", 100, 18);
Heroe lyra = new Heroe("Lyra", 85, 22);

aldric.Presentarse();
lyra.Presentarse();

aldric.Atacar(lyra); // Lyra pasa de 85 a 67 de vida
lyra.Presentarse();
```

**¿Qué hace este fragmento?** Crea dos objetos distintos a partir del mismo molde `Heroe`. Cuando `aldric` llama a `Atacar(lyra)`, solo cambia `lyra.Vida`, mientras `aldric` conserva sus 100 HP intactos.

---

## 3. Constructores y Sobrecarga

A veces quieres crear un objeto especificando todos los datos y otras veces usar valores iniciales rápidos. En C# puedes definir **varios constructores** con distintos parámetros (**[sobrecarga de constructores](# "Tener dos o más constructores con el mismo nombre pero distintos parámetros")**) y encadenarlos usando `: this(...)`:

```csharp
public class Pocion
{
    public string Nombre { get; set; }
    public int Curacion { get; set; }

    public Pocion(string nombre, int curacion)
    {
        Nombre = nombre;
        Curacion = curacion;
    }

    // Sobrecarga: delega en el constructor principal con valores por defecto
    public Pocion() : this("Poción Menor", 25)
    {
    }
}

var pocionBasica = new Pocion();
var elixir = new Pocion("Elixir Mayor", 80);
```

**¿Qué hace este ejemplo?** Permite crear pociones de forma rápida (`new Pocion()`) con valores por defecto, o personalizadas (`new Pocion("Elixir Mayor", 80)`), sin repetir las asignaciones `Nombre = ...; Curacion = ...;`.

---

## 4. `this`, Miembros de Instancia vs. `static`

- **[`this`](# "Referencia al objeto actual desde dentro de sus propios métodos o constructor")** hace referencia al objeto actual dentro de un método o constructor. Se usa sobre todo para desambiguar parámetros con el mismo nombre o encadenar constructores.
- **[`static`](# "Miembro que pertenece a la clase completa y se comparte entre todas las instancias")** pertenece a la **clase completa**, no a un objeto individual. Útil para contadores globales o constantes del juego.

```csharp
public class Monstruo
{
    public static int TotalCreados { get; private set; } = 0; // Compartido por toda la clase

    public string Nombre { get; set; }
    public int Vida { get; set; }

    public Monstruo(string nombre, int vida)
    {
        Nombre = nombre;
        Vida = vida;
        TotalCreados++;
    }
}

var goblin = new Monstruo("Goblin", 30);
var orco = new Monstruo("Orco", 60);

Console.WriteLine($"Monstruos en el calabozo: {Monstruo.TotalCreados}"); // 2
```

**¿Qué hace este ejemplo?** Lleva la cuenta de cuántos monstruos se han instanciado en total. `goblin.Nombre` pertenece solo al goblin, pero `Monstruo.TotalCreados` es un marcador global compartido.

---

## 5. Propiedades Calculadas y `ToString()`

No todo debe guardarse en memoria: algunas propiedades se calculan al instante con `=>`. Además, sobrescribir `ToString()` facilita imprimir objetos en consola.

```csharp
public class Heroe
{
    public string Nombre { get; set; }
    public int Vida { get; set; }
    public bool EstaVivo => Vida > 0; // Se calcula al leerla

    public Heroe(string nombre, int vida)
    {
        Nombre = nombre;
        Vida = vida;
    }

    public override string ToString() => $"{Nombre} [HP: {Vida}]";
}
```

**¿Qué hace este ejemplo?**

- `EstaVivo` siempre está sincronizada con `Vida`: si `Vida` baja a `0`, `EstaVivo` pasa a `false` al instante sin tener que actualizar una segunda variable.
- `ToString()` define cómo se muestra el objeto en texto (sin esto, `Console.WriteLine(heroe)` imprimiría solo el nombre técnico de la clase).

---

## 🧪 Mini-Reto del Nivel 2

Intenta diseñar mentalmente (o en un archivo de prueba) una clase `Cofre`:

1. Propiedades: `Contenido` (`string`), `Oro` (`int`) y `EstaAbierto` (`bool`, por defecto `false`).
2. Constructor que reciba `contenido` y `oro`.
3. Método `Abrir()` que si ya estaba abierto imprima `"El cofre está vacío"`, y si estaba cerrado lo marque como abierto y muestre lo encontrado.

---

## 📌 Resumen

- Una **clase** define la estructura y el comportamiento; un **objeto** es una instancia creada con `new`.
- Los **constructores** garantizan que el objeto nazca en un estado válido.
- Las **propiedades** exponen el estado y los **métodos** definen las acciones.
- Lo `static` es compartido por toda la clase, mientras que lo normal pertenece a cada instancia.

---

⬅️ [Nivel 1 — Plan General y Diagramas](01-planificacion-y-diagramas-rpg.md) | ➡️ **Siguiente:** [Nivel 3 — Encapsulamiento](03-encapsulamiento.md)
