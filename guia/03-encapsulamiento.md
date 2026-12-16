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
    // Campo privado con guion bajo (convención de C#): oculto para el resto del código
    private int _vida;

    public string Nombre { get; } // Solo lectura: se fija en el constructor y nunca cambia
    public int VidaMaxima { get; private set; } // Cualquiera la lee, solo esta clase la modifica
    public int Oro { get; private set; }

    public int Vida
    {
        get => _vida; // Al leer Vida, devuelve el campo privado _vida
        // Al escribir Vida (solo internamente), Math.Clamp fuerza el valor entre 0 y VidaMaxima
        private set => _vida = Math.Clamp(value, 0, VidaMaxima);
    }

    public bool EstaVivo => Vida > 0;

    public PersonajeSeguro(string nombre, int vidaMaxima, int oroInicial = 0)
    {
        // Validaciones defensivas: impiden crear un personaje sin nombre o con vida inválida
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));

        if (vidaMaxima <= 0)
            throw new ArgumentOutOfRangeException(nameof(vidaMaxima), "La vida máxima debe ser positiva.");

        Nombre = nombre;
        VidaMaxima = vidaMaxima;
        Vida = vidaMaxima;              // Arranca con la vida llena
        Oro = Math.Max(0, oroInicial);  // Si pasan oro negativo, lo deja en 0
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0) return; // Ignora daños inválidos (0 o negativos)

        Vida -= cantidad; // Pasa por el "private set" -> si baja de 0, queda en 0 exacto
        Console.WriteLine($"{Nombre} recibe {cantidad} de daño. (HP: {Vida}/{VidaMaxima})");
    }

    public void Curar(int cantidad)
    {
        if (!EstaVivo || cantidad <= 0) return; // Un personaje caído no puede curarse

        int vidaAnterior = Vida;
        Vida += cantidad; // Pasa por el "private set" -> nunca superará VidaMaxima
        int curadoReal = Vida - vidaAnterior; // Calcula cuánto subió realmente
        Console.WriteLine($"{Nombre} recupera {curadoReal} HP. (HP: {Vida}/{VidaMaxima})");
    }

    public bool GastarOro(int costo)
    {
        // Rechaza compras de costo inválido o si no alcanza el dinero
        if (costo <= 0 || costo > Oro)
            return false;

        Oro -= costo;
        return true; // Confirma al llamador que el pago se realizó
    }

    public void GanarOro(int cantidad)
    {
        if (cantidad > 0) // Solo suma cantidades positivas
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

// paladin.Vida = -500;  // ❌ Error de compilación: el setter es private (no te deja compilar trampas)
// paladin.Oro = 99999;  // ❌ Error de compilación: solo modificable vía GanarOro / GastarOro

paladin.RecibirDanio(200); // ✅ Aunque recibió 200 de daño, Vida queda fijada en 0 (no -80)
paladin.Curar(50);         // ✅ No hace nada porque EstaVivo ya es false

bool comproEspada = paladin.GastarOro(80); // ✅ Devuelve false y su oro sigue intacto en 50
```
**¿Qué hace este fragmento?** Demuestra cómo el compilador bloquea asignaciones directas peligrosas y cómo los métodos públicos mantienen al objeto siempre en un estado coherente.

---

## 4. Propiedades `init` y Objetos Inmutables

Desde C# 9 puedes usar [`init`](# "Permite asignar la propiedad al crear el objeto y la vuelve de solo lectura después") en lugar de `set`: permite asignar el valor solo al crear el objeto (en el constructor o con inicializador de objetos), haciéndolo [inmutable](# "Objeto cuyo estado no puede cambiarse después de ser creado") después.

```csharp
public class EstadisticasBase
{
    // "init" permite asignar el valor al construir el objeto, y lo congela después
    public int Fuerza { get; init; }
    public int Inteligencia { get; init; }
    public int Agilidad { get; init; }
}

// Inicializador de objeto: asigna las propiedades por nombre dentro de { ... }
var stats = new EstadisticasBase
{
    Fuerza = 14,
    Inteligencia = 8,
    Agilidad = 10
};

// stats.Fuerza = 99; // ❌ Error de compilación: solo modificable durante la inicialización
```
**¿Qué hace este ejemplo?** Crea una ficha de atributos iniciales que puedes leer en todo el juego pero nadie podrá alterar después de creada.

---

## 5. Principio "[Tell, Don't Ask](# "Pídele al objeto que ejecute la operación en vez de leer sus datos y decidir por fuera")" (Ordena, no preguntes)

En lugar de pedirle todos los datos a un objeto para decidir afuera, pídele al objeto que ejecute la acción:

```csharp
// ❌ Mal: la tienda inspecciona el Oro del héroe y lo modifica por fuera (rompe el encapsulamiento)
if (heroe.Oro >= pocion.Precio)
{
    heroe.Oro -= pocion.Precio;
}

// ✅ Bien: la tienda le PIDE al héroe que gaste el oro; el héroe valida y ejecuta la operación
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
