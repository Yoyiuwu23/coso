# 🟢 Nivel 3: Encapsulamiento y Modificadores de Acceso

> **Objetivo:** Proteger el estado interno de tus personajes para evitar estados imposibles (como vida negativa, oro infinito o superar la vida máxima).

---

## 1. El problema de dejar todo `public`

En el Nivel 2 escribimos `objetivo.Vida -= Ataque;` desde fuera de la clase. ¿Qué pasaría si otro código hiciera esto?

```csharp
heroe.Vida = -9999;   // ¡Vida negativa sin control!
heroe.Vida = 50000;   // ¡Más vida que su límite máximo!
heroe.Oro = -100;     // ¡Deuda mágica que rompe la tienda!
```

El **[encapsulamiento](# "Ocultar los detalles internos de una clase y exponer solo métodos seguros para cambiar su estado")** es el primer pilar de la POO: consiste en **ocultar los detalles internos** de una clase y exponer únicamente operaciones seguras que mantengan las reglas del juego (**[invariantes](# "Condiciones que jamás deben romperse en un objeto válido, por ejemplo 0 <= Vida <= VidaMaxima")**).

---

## 2. Modificadores de Acceso en C#

| Modificador | ¿Quién puede acceder? | Uso típico en un RPG |
| :--- | :--- | :--- |
| `public` | Cualquier clase del programa | Acciones del jugador (`Atacar()`, `Nombre`, `EstaVivo`) |
| `private` | Solo la propia clase | Campos internos (`_vida`, `_oro`), cálculos auxiliares |
| `protected` | La clase y sus clases hijas (herencia) | Métodos de soporte para subclases (`RecibirExperiencia()`) |
| `internal` | Cualquier clase del mismo proyecto (ensamblado) | Clases internas del motor del juego |

---

## 3. Propiedades con Validación y `private set`

En C#, tienes dos herramientas clave para encapsular estado:

1. **Propiedad con [campo de respaldo (*backing field*)](# "Variable privada como _vida donde realmente se guarda el dato detrás de una propiedad"):** Te permite validar o limitar un valor al asignarlo.
2. **[`private set`](# "Permite leer la propiedad desde fuera, pero solo la propia clase puede modificarla"):** Permite que cualquiera *lea* la propiedad, pero solo la propia clase pueda *modificarla* mediante métodos controlados.

```csharp
public class PersonajeSeguro
{
    private int _vida;

    public string Nombre { get; }
    public int VidaMaxima { get; private set; }
    public int Oro { get; private set; }

    public int Vida
    {
        get => _vida;
        private set => _vida = Math.Clamp(value, 0, VidaMaxima); // Mantiene la vida entre 0 y VidaMaxima
    }

    public bool EstaVivo => Vida > 0;

    public PersonajeSeguro(string nombre, int vidaMaxima, int oroInicial = 0)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));

        if (vidaMaxima <= 0)
            throw new ArgumentOutOfRangeException(nameof(vidaMaxima), "La vida máxima debe ser positiva.");

        Nombre = nombre;
        VidaMaxima = vidaMaxima;
        Vida = vidaMaxima;
        Oro = Math.Max(0, oroInicial);
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0) return;

        Vida -= cantidad;
        Console.WriteLine($"{Nombre} recibe {cantidad} de daño. (HP: {Vida}/{VidaMaxima})");
    }

    public void Curar(int cantidad)
    {
        if (!EstaVivo || cantidad <= 0) return;

        int vidaAnterior = Vida;
        Vida += cantidad;
        int curadoReal = Vida - vidaAnterior;
        Console.WriteLine($"{Nombre} recupera {curadoReal} HP. (HP: {Vida}/{VidaMaxima})");
    }

    public bool GastarOro(int costo)
    {
        if (costo <= 0 || costo > Oro)
            return false;

        Oro -= costo;
        return true;
    }

    public void GanarOro(int cantidad)
    {
        if (cantidad > 0)
            Oro += cantidad;
    }
}
```

**¿Qué hace esta clase?** Protege las reglas del juego dentro de `PersonajeSeguro`:
- El constructor rechaza nombres vacíos o vidas `<= 0`.
- `Vida` usa `Math.Clamp(value, 0, VidaMaxima)` dentro de un `private set` para que nadie pueda dejarla en `-50` ni en `9999`.
- `Curar` comprueba `!EstaVivo` para que no puedas curar a un héroe ya derrotado.
- `GastarOro` devuelve `bool` (`true`/`false`) avisando si el oro alcanzó o no.

### ¿Por qué esto es mucho mejor?

```csharp
var paladin = new PersonajeSeguro("Seraphina", 120, 50);

// paladin.Vida = -500;  // ❌ Error de compilación: el setter es private
// paladin.Oro = 99999;  // ❌ Error de compilación

paladin.RecibirDanio(200); // Vida queda fijada en 0
paladin.Curar(50);         // No cura porque !EstaVivo

bool comproEspada = paladin.GastarOro(80); // false
```
**¿Qué hace este fragmento?** Demuestra cómo el compilador bloquea asignaciones directas peligrosas y cómo los métodos públicos mantienen al objeto siempre en un estado coherente.

---

## 4. Propiedades `init` y Objetos Inmutables

Desde C# 9 puedes usar [`init`](# "Permite asignar la propiedad al crear el objeto y la vuelve de solo lectura después") en lugar de `set`: permite asignar el valor solo al crear el objeto (en el constructor o con inicializador de objetos), haciéndolo [inmutable](# "Objeto cuyo estado no puede cambiarse después de ser creado") después.

```csharp
public class EstadisticasBase
{
    public int Fuerza { get; init; }
    public int Inteligencia { get; init; }
    public int Agilidad { get; init; }
}

var stats = new EstadisticasBase
{
    Fuerza = 14,
    Inteligencia = 8,
    Agilidad = 10
};

// stats.Fuerza = 99; // ❌ Error: solo modificable al crear el objeto
```
**¿Qué hace este ejemplo?** Crea una ficha de atributos iniciales que puedes leer en todo el juego pero nadie podrá alterar después de creada.

---

## 5. Principio "[Tell, Don't Ask](# "Pídele al objeto que ejecute la operación en vez de leer sus datos y decidir por fuera")" (Ordena, no preguntes)

En lugar de pedirle todos los datos a un objeto para decidir afuera, pídele al objeto que ejecute la acción:

```csharp
// ❌ Mal: lógica expuesta fuera de la clase
if (heroe.Oro >= pocion.Precio)
{
    heroe.Oro -= pocion.Precio;
}

// ✅ Bien: el objeto valida y aplica sus propias reglas
if (heroe.GastarOro(pocion.Precio))
{
    Console.WriteLine("¡Compra realizada!");
}
```
**¿Qué hace?** Evita duplicar validaciones de saldo por todo el código: toda la regla de cómo se gasta el oro vive en un único lugar (`GastarOro`).

---

## 🧪 Mini-Reto del Nivel 3

Agrega un sistema de **Maná** a `PersonajeSeguro`:
1. Propiedades `Mana` y `ManaMaximo` encapsuladas (nunca menor a 0 ni mayor a `ManaMaximo`).
2. Método `bool ConsumirMana(int costo)` que solo descuente maná si hay suficiente y devuelva `true` o `false`.
3. Método `void RegenerarMana(int cantidad)`.

---

## 📌 Resumen

- El **encapsulamiento** evita estados inválidos protegiendo los datos con `private` y `private set`.
- Valida los argumentos en el **constructor** para que no existan objetos corruptos.
- Usa `Math.Clamp` y métodos con intención clara (`RecibirDanio`, `Curar`, `GastarOro`) en lugar de modificar variables directamente.

---

⬅️ [Nivel 2 — Clases y Objetos](02-clases-y-objetos.md) | ➡️ **Siguiente:** [Nivel 4 — Herencia y Polimorfismo](04-herencia-y-polimorfismo.md)
