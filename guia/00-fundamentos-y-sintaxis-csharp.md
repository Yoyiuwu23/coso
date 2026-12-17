# 📘 Nivel 0: Fundamentos de C# — Tipos de Datos, Clases Públicas/Privadas y Sintaxis

> **Objetivo:** Dominar los pilares del lenguaje C# (tipos de datos, memoria por valor vs. referencia, visibilidad de clases `public`/`private`/`internal` y sintaxis esencial) con ejemplos prácticos del RPG antes o durante tu recorrido por la POO.

---

## 1. Tipos de Datos en C#

C# es un lenguaje **[fuertemente tipado](# "Cada variable tiene un tipo fijo validado al compilar; evita mezclar texto con números por accidente")**: cada variable tiene un tipo definido y el compilador verifica que no mezcles tipos incompatibles (por ejemplo, no puedes guardar `"Goblin"` dentro de un `int`). Esto detecta errores antes incluso de ejecutar el juego.

### 1.1 Tipos integrados más usados

| Tipo | Categoría | Qué guarda | Ejemplo RPG |
| :--- | :--- | :--- | :--- |
| `int` | Entero (32 bits) | Números enteros (`-2,147,483,648` a `2,147,483,647`) | `int vida = 100;` |
| `long` | Entero grande (64 bits) | Enteros muy grandes (sufijo `L`) | `long xpTotal = 5_000_000L;` |
| `byte` | Entero pequeño (8 bits) | Valores de `0` a `255` | `byte nivel = 15;` |
| `double` | Decimal (64 bits) | Decimales generales (rápido para cálculos y `%`) | `double probCritico = 0.25;` |
| `float` | Decimal (32 bits) | Decimales ligeros (sufijo `f`, muy usado en Unity) | `float velocidad = 4.5f;` |
| `decimal` | Decimal exacto (128 bits) | Precisión exacta para dinero/economía (sufijo `m`) | `decimal precio = 19.95m;` |
| `bool` | Booleano | Solo `true` o `false` | `bool estaVivo = true;` |
| `char` | Carácter | Un único carácter entre comillas simples `' '` | `char rango = 'S';` |
| `string` | Cadena de texto | Texto entre comillas dobles `" "` (inmutable) | `string nombre = "Aldric";` |

#### Dos detalles importantes al usar números en C#
1. **Separador de miles (`_`):** Puedes escribir `int oro = 1_000_000;` para leer números grandes sin cambiar su valor.
2. **Trampa clásica de la división entera:** En C#, dividir dos `int` **descarta los decimales**:
   ```csharp
   int a = 5 / 2;       // Resultado: 2 (división entera)
   double b = 5 / 2;    // Resultado: 2.0 (dividió enteros antes de guardar en double)
   double c = 5 / 2.0;  // Resultado: 2.5 (al menos uno es double)
   ```
   **¿Por qué `double` vs `decimal`?** `double` es rapidísimo para porcentajes de combate (`0.25`, `1.8`), pero tiene microimprecisiones binarias (`0.1 + 0.2 == 0.30000000000000004`); para precios bancarios reales se usa `decimal` (`0.1m + 0.2m == 0.3m`).

---

### 1.2 Tipos por Valor vs. Tipos por Referencia

Una distinción fundamental en C# es cómo se copian y almacenan los datos en memoria:

```text
  POR VALOR (int, bool, double)         POR REFERENCIA (class, List<T>)
  ┌──────────┐   ┌──────────┐           ┌─────────┐       ┌──────────────────┐
  │ vidaA:100│   │ vidaB:50 │           │ heroe1  │──────►│ Objeto Heroe     │
  └──────────┘   └──────────┘           └─────────┘       │ Nombre: "Aldric" │
  (Cada variable tiene su copia)        ┌─────────┐       │ Vida: 40         │
                                        │ heroe2  │──────►└──────────────────┘
                                        └─────────┘       (Ambos apuntan al mismo)
```

- **[Tipos por valor](# "Guardan el dato directamente; copiar la variable duplica el valor en memoria") (`int`, `double`, `bool`, `char`, `enum`, `struct`):**
  Al asignar una variable a otra (o pasarla a un método), se **copia el valor**. Cambiar la copia no afecta al original.
  ```csharp
  int vidaA = 100;
  int vidaB = vidaA; // Copia el valor
  vidaB = 50;        // vidaA sigue en 100
  ```
  > **¿Qué hace?** Al ser `int` un tipo por valor, `vidaB = vidaA` duplica el número. Cada variable vive por separado.

- **[Tipos por referencia](# "Guardan la dirección de memoria donde vive el objeto; dos variables pueden apuntar al mismo objeto") (`class`, `string`, `List<T>`, arreglos `[]`, `interface`):**
  La variable guarda una **referencia (dirección)** al objeto en memoria. Dos variables pueden apuntar al mismo objeto.
  ```csharp
  var heroe1 = new Heroe("Aldric", 100);
  var heroe2 = heroe1; // Ambos apuntan al mismo objeto en memoria
  heroe2.Vida = 40;    // ¡heroe1.Vida también cambia a 40!
  ```
  > **¿Qué hace?** Al ser `Heroe` una `class` (tipo por referencia), `heroe2` es otro "apuntador" al mismo personaje en memoria. Solo existiría un segundo personaje si usaras `new Heroe(...)` otra vez.
  *(Nota: `string` es un tipo por referencia, pero es **inmutable**; cada vez que lo modificas se crea una nueva cadena en lugar de alterar la anterior).*

#### Ejemplo práctico al pasar parámetros a un método
```csharp
void IntentarBajarNumero(int numero) => numero = 0;        // Solo cambia la copia local
void CurarHeroe(Heroe h) => h.Vida += 20;                  // Modifica el objeto real

int oro = 50;
IntentarBajarNumero(oro); // oro sigue valiendo 50

var aldric = new Heroe("Aldric", 80);
CurarHeroe(aldric);       // aldric.Vida ahora vale 100
```
**¿Qué hace este ejemplo?** Explica por qué un método `Atacar(Personaje objetivo)` puede descontar vida al enemigo real: porque `Personaje` es una `class` (referencia) y no una copia temporal.

---

### 1.3 Inferencia de tipos (`var`), Constantes (`const` / `readonly`) y Anulables (`?`)

```csharp
var nombreHeroe = "Lyra";         // Inferido como string
var ataque = 18;                  // Inferido como int
var mochila = new List<string>();

const int NivelMaximo = 99;       // Fijo en compilación (nunca cambia)
public readonly string IdPartida = Guid.NewGuid().ToString(); // Fijo por instancia

int? bonusTemporal = null;        // "?" permite explícitamente el valor null
string? tituloEspecial = null;

int longitud = tituloEspecial?.Length ?? 0; // "?." evita crash si es null; "??" da valor por defecto
tituloEspecial ??= "Aventurero";            // Asigna solo si seguía siendo null
```

**¿Qué hace este bloque?**
- `var` ahorra escribir tipos largos, pero `nombreHeroe` sigue siendo estrictamente `string` (no puedes luego asignarle `123`).
- `const` fija reglas globales inmutables en compilación (como `Armadura.ReduccionMaxima = 0.75`); `readonly` fija datos por objeto al crearse (como la ruta `_connectionString` en `RepositorioPartidas`).
- `?.`, `??` y `??=` protegen tu programa contra [`NullReferenceException`](# "Error en ejecución que ocurre al intentar usar una propiedad o método de una variable que vale null"). Por ejemplo, en nuestro RPG usamos `ArmaEquipada?.DanioExtra ?? 0`: si el héroe está desarmado (`null`), aporta `0` de daño sin explotar.

---

### 1.4 Conversiones de tipos (Casting y Parsing)

```csharp
int entero = 15;
double decimalAuto = entero; // Conversión implícita: 15.0

double danioCalculado = 18.7;
int danioTruncado = (int)danioCalculado;              // 18 (trunca decimales)
int danioRedondeado = (int)Math.Round(danioCalculado); // 19 (redondea antes de convertir)

Console.Write("Elige una opción: ");
string? entrada = Console.ReadLine();

if (int.TryParse(entrada, out int opcion))
{
    Console.WriteLine($"Elegiste el número {opcion}.");
}
else
{
    Console.WriteLine("Eso no es un número válido.");
}
```

**¿Qué hace este bloque?**
- `(int)` fuerza la conversión truncando los decimales; por eso en cálculos de críticos o armaduras de este RPG verás `(int)Math.Round(...)`.
- `int.TryParse(..., out int opcion)` evita que el juego se cierre con error si el jugador escribe `"hola"` en lugar de un número.

---

## 2. Clases Públicas, Privadas e Internas (Modificadores de Acceso)

En C#, la visibilidad controla **desde dónde** se puede ver y usar una clase o sus miembros (campos, propiedades y métodos).

### 2.1 Regla clave: Clases de nivel superior vs. Clases anidadas

Esta es una de las dudas más comunes al aprender C#:

1. **[Clases de nivel superior](# "Clases declaradas directo en un namespace; nunca pueden ser private ni protected")** (declaradas directamente dentro de un `namespace`):
   - Solo pueden ser **`public`**, **`internal`** (el valor por defecto si no escribes nada) o **`file`** (desde C# 11, visible solo dentro del mismo archivo `.cs`).
   - **NO** pueden ser `private` ni `protected` (si intentas `private class Heroe` en un archivo normal, C# lanza el error de compilación `CS1527` porque nadie podría usarla jamás).

2. **[Clases anidadas](# "Clases declaradas dentro de otra clase; sí pueden ser private para ocultar detalles internos")** (declaradas *dentro* de otra clase):
   - **SÍ pueden ser `private`, `protected`, `internal` o `public`**, porque funcionan como un miembro más de la clase contenedora.
   - Una **`private class`** sirve para encapsular estructuras auxiliares internas que el resto del programa no necesita conocer.

```csharp
namespace RpgDemo;

public class Personaje
{
    private readonly List<EfectoTemporal> _efectos = new();

    public string Nombre { get; }

    public Personaje(string nombre) => Nombre = nombre;

    public void AplicarVeneno(int danio, int turnos)
    {
        _efectos.Add(new EfectoTemporal("Veneno", danio, turnos));
    }

    // Clase anidada privada: solo Personaje puede usarla
    private class EfectoTemporal
    {
        public string Nombre { get; }
        public int DanioPorTurno { get; }
        public int TurnosRestantes { get; set; }

        public EfectoTemporal(string nombre, int danio, int turnos)
        {
            Nombre = nombre;
            DanioPorTurno = danio;
            TurnosRestantes = turnos;
        }
    }
}

internal class BalanceadorInterno
{
    public static int CalcularCritico(int ataque) => ataque * 2;
}

file class AyudanteLocal
{
    public static string Formatear(string texto) => $"[RPG] {texto}";
}
```

**¿Qué hace cada clase del ejemplo?**
1. **`public class Personaje`**: Es la ficha principal del héroe; tanto este proyecto (`RpgConsola`) como proyectos externos que lo referencien (`RpgVentana` o `RpgConsola.Tests`) pueden usarla.
2. **`private class EfectoTemporal`**: Vive escondida dentro de `Personaje`. Cuando llamas `AplicarVeneno`, `Personaje` crea internamente un `EfectoTemporal` y lo añade a `_efectos`, sin que nadie fuera pueda alterarlo.
3. **`internal class BalanceadorInterno`**: Funciona en todo `RpgConsola`, pero queda invisible para otros proyectos como `RpgVentana`.
4. **`file class AyudanteLocal`**: Únicamente existe dentro de ese archivo `.cs`, ideal para utilidades pequeñas que no quieres exponer ni siquiera al resto de tu proyecto.

### 2.2 Ejemplo real entre dos proyectos: `RpgConsola` vs `RpgVentana`

En nuestra solución `GuiaPooRpg.sln`, el proyecto `RpgVentana` referencia a `RpgConsola`:
- `RpgVentana` **sí puede** crear `new Guerrero("Aldric")` porque `Guerrero` es **`public`**.
- `RpgVentana` **no puede** llamar directamente a `heroe.RestaurarProgreso(...)` porque ese método es **`internal`** de `RpgConsola` (solo lo usa `RepositorioPartidas` dentro del mismo ensamblado).
- Nadie fuera de `Personaje` **puede** tocar `_vida` porque es **`private`**.

### 2.3 Tabla resumen de modificadores de acceso

| Modificador | ¿Válido en clase de nivel superior? | ¿Válido en clase anidada o miembro? | Alcance / Visibilidad |
| :--- | :---: | :---: | :--- |
| `public` | ✅ Sí | ✅ Sí | Accesible desde cualquier código (mismo proyecto u otros). |
| `internal` | ✅ Sí *(defecto)* | ✅ Sí | Accesible solo dentro del mismo proyecto (ensamblado). |
| `private` | ❌ No | ✅ Sí *(defecto en miembros)* | Accesible únicamente dentro de la clase donde se declara. |
| `protected` | ❌ No | ✅ Sí | Accesible dentro de la propia clase y en sus clases hijas. |
| `protected internal` | ❌ No | ✅ Sí | Accesible en el mismo proyecto **o** desde clases hijas en otros proyectos. |
| `private protected` | ❌ No | ✅ Sí | Accesible solo en clases hijas **dentro** del mismo proyecto. |
| `file` | ✅ Sí (C# 11+) | ❌ No | Visible únicamente dentro del archivo `.cs` actual. |

> **Regla práctica de diseño:** Haz `public` únicamente lo que otras partes del juego necesitan usar; mantén `private` los detalles internos (`_vida`, clases auxiliares anidadas) e `internal` las herramientas propias de un proyecto.

---

## 3. Sintaxis Esencial del Lenguaje C#

### 3.1 Estructura de un archivo `.cs` y punto de entrada

```csharp
using System;
using System.Collections.Generic;

namespace RpgConsola.Ejemplos;

/// <summary>
/// Representa un cofre de tesoro en una mazmorra.
/// </summary>
public class Cofre
{
    // Comentario de una línea
    /* Comentario
       de varias líneas */
    public int Oro { get; } = 50;
}
```
**¿Qué hace este archivo?** Define una clase `Cofre` dentro del espacio de nombres `RpgConsola.Ejemplos` cuya única propiedad `Oro` vale siempre `50` y no puede reasignarse desde fuera.

- Todas las sentencias terminan en **punto y coma (`;`)**.
- Los bloques de código se delimitan con **llaves (`{ ... }`)**.
- C# distingue **mayúsculas de minúsculas** ([*case-sensitive*](# "Vida y vida son dos nombres completamente distintos para C#")): `Vida` y `vida` son identificadores distintos.
- Todo programa clásico arranca en un método llamado **`Main`** (como `public static void Main(string[] args)` en [Program.cs](../ejercicio-final/Program.cs)).

---

### 3.2 Cadenas de texto (Interpolación, Formato y Métodos Útiles)

```csharp
string heroe = "  Thorin  ";
int hp = 95;
double reduccion = 0.25;

string limpio = heroe.Trim(); // "Thorin" (quita espacios al inicio y final)
string estado = $"Héroe: {limpio} | HP: {hp} | Defensa: {reduccion:P0}"; // "Defensa: 25%"
string rutaGuardado = @"C:\Juegos\Rpg\partida1.json";

string banner = """
    =====================
      BIENVENIDO AL RPG
    =====================
    """;
```
**¿Qué hace?**
- `$"..."` incrusta variables e incluso especificadores de formato como `:P0` (porcentaje sin decimales).
- `.Trim()`, `.ToUpperInvariant()`, `.Contains(...)` y `string.IsNullOrWhiteSpace(...)` limpian y validan entradas escritas por el jugador en consola.
- `@"..."` ignora barras invertidas (ideal para rutas de Windows) y `"""..."""` conserva bloques multilínea completos.

---

### 3.3 Operadores y Pattern Matching (`is`)

| Categoría | Operadores | Ejemplo |
| :--- | :--- | :--- |
| Aritméticos | `+`, `-`, `*`, `/`, `%` (módulo/residuo) | `int resto = 10 % 3; // 1` |
| Asignación compuesta | `+=`, `-=`, `*=`, `/=`, `++`, `--` | `vida -= 15; nivel++;` |
| Comparación | `==`, `!=`, `<`, `>`, `<=`, `>=` | `if (vida <= 0)` |
| Lógicos | `&&` (Y), `\|\|` (O), `!` (NO) | `if (estaVivo && mana >= 20)` |
| Ternario | `condicion ? siTrue : siFalse` | `string msg = estaVivo ? "Vivo" : "Caído";` |
| Nulos | `?.`, `??`, `??=`, `is null`, `is not null` | `int extra = arma?.DanioExtra ?? 0;` |

Además, C# moderno incluye **[Pattern Matching](# "Comprueba si un objeto es de cierto tipo y lo guarda convertido en una variable al mismo tiempo")** con `is`:

```csharp
if (objeto is Armadura armadura)
{
    Console.WriteLine($"Armadura equipada: -{armadura.PorcentajeEntero}% daño");
}
```
**¿Qué hace?** Verifica en un solo paso si `objeto` es realmente una `Armadura` y la guarda ya convertida en la variable `armadura` (sin riesgo de error de conversión).

---

### 3.4 Arreglos (`[]`) vs. Listas (`List<T>`)

```csharp
// Arreglo (tamaño fijo): ideal para sprites o datos que nunca cambian de longitud
string[] sprite = { " ▄█▄ ", " ███ " };

// Lista (tamaño dinámico): ideal para inventarios o enemigos donde agregas y quitas
List<string> mochila = new() { "Poción Menor" };
mochila.Add("Espada Corta");
mochila.Remove("Poción Menor");
```
**¿Qué hace?** Los arreglos (`string[]`) tienen tamaño fijo desde que nacen; `List<T>` crece y se encoge dinámicamente con `.Add()` y `.Remove()`.

---

### 3.5 Control de flujo: Condicionales y Bucles

#### `if / else if / else`
```csharp
if (vida <= 0)
{
    Console.WriteLine("Has sido derrotado.");
}
else if (vida < 25)
{
    Console.WriteLine("¡Peligro! Tu vida es crítica.");
}
else
{
    Console.WriteLine("Sigues en pie de combate.");
}
```
> **¿Qué hace?** Evalúa las condiciones de arriba hacia abajo y ejecuta **solo el primer bloque** que sea verdadero.

#### `switch` clásico y `switch` expression (C# moderno)
```csharp
switch (opcion)
{
    case "1":
        Atacar();
        break;
    case "2":
        Defender();
        break;
    default:
        Console.WriteLine("Opción inválida.");
        break;
}

string descripcionRareza = rareza switch
{
    "Comun" => "Objeto estándar",
    "Raro" => "Objeto valioso",
    "Legendario" => "Artefacto único",
    _ => "Desconocido" // Comodín equivalente a default
};
```
> **¿Qué hace?** El `switch` clásico sirve para **ejecutar acciones** según una opción; el `switch` expression sirve para **calcular y devolver un valor** en menos líneas.

#### Bucles (`for`, `foreach`, `while`, `do-while`) + `break` y `continue`
```csharp
for (int turno = 1; turno <= 3; turno++)
{
    Console.WriteLine($"Ronda {turno}");
}

List<string> enemigos = new() { "Goblin", "Orco", "Esqueleto" };
foreach (string enemigo in enemigos)
{
    Console.WriteLine($"Enemigo avistado: {enemigo}");
}

while (heroe.EstaVivo && enemigo.EstaVivo)
{
    if (opcion == "huir") break;      // Sale del bucle de combate inmediatamente
    if (opcion == "") continue;       // Salta esta vuelta y vuelve a preguntar sin gastar turno
    EjecutarTurno();
}

string? respuesta;
do
{
    Console.Write("¿Deseas continuar? (s/n): ");
    respuesta = Console.ReadLine()?.ToLower();
} while (respuesta != "s" && respuesta != "n");
```
**¿Qué hace cada bucle?**
- `for`: ideal cuando sabes cuántas vueltas dar (`1` a `3`).
- `foreach`: el más seguro y limpio para recorrer listas completas.
- `while`: repite mientras siga cumpliéndose una condición (puede dar `0` vueltas si ya era falsa).
- `do-while`: garantiza que el bloque se ejecute **al menos 1 vez** (perfecto para validar entradas del usuario).
- `break` corta todo el bucle; `continue` salta solo la iteración actual.

---

### 3.6 Métodos, Parámetros, Tuplas y Expresiones Lambda (`=>`)

```csharp
public int CalcularDanio(int ataqueBase, double multiplicador = 1.0)
{
    return (int)Math.Round(ataqueBase * multiplicador);
}

int danio = CalcularDanio(ataqueBase: 16, multiplicador: 1.5); // 24

public bool EsCritico(double tirada) => tirada < 0.25;
public void MostrarSaludo(string nombre) => Console.WriteLine($"¡Hola, {nombre}!");

// Tupla de retorno: devuelve dos valores juntos sin crear una clase extra
public (string Mensaje, int Danio) EjecutarGolpe(int fuerza) => ($"¡Golpe de {fuerza}!", fuerza);

var (texto, puntos) = EjecutarGolpe(25); // Desempaqueta ambos valores en variables separadas
```
**¿Qué hace este bloque?** Muestra métodos con retorno, `void` (sin retorno), parámetros opcionales/nombrados, lambdas con `=>` y **tuplas `(string, int)`** (exactamente la firma que usa `UsarHabilidadEspecial` en nuestro RPG).

---

### 3.7 Manejo de Excepciones (`try / catch / finally`) y `using`

Las [excepciones](# "Errores controlados en ejecución que puedes atrapar con try/catch en lugar de cerrar el programa") permiten capturar errores en tiempo de ejecución sin que el programa se cierre de golpe:

```csharp
try
{
    int costo = int.Parse("no-es-numero");
}
catch (FormatException ex)
{
    Console.WriteLine($"Error de formato: {ex.Message}");
}
finally
{
    Console.WriteLine("Operación finalizada."); // Se ejecuta siempre
}
```

Para lanzar tu propia validación en un constructor o método usa `throw`, y para recursos como archivos o conexiones SQLite usa **`using var`** (libera el recurso automáticamente al salir del bloque):

```csharp
if (vidaMaxima <= 0)
    throw new ArgumentOutOfRangeException(nameof(vidaMaxima), "La vida debe ser mayor a 0.");

using var conexion = new SqliteConnection("Data Source=rpg.db");
```
**¿Qué hace?** `try/catch/finally` intercepta errores esperables sin cerrar el juego; `throw` rechaza datos inválidos antes de corromper un objeto; `using var` garantiza que archivos y bases de datos se cierren solos al terminar.

---

### 3.8 Convenciones de Nombres Estándar en C#

Seguir las convenciones oficiales de .NET hace que tu código se lea como el de cualquier proyecto profesional:

| Elemento | Convención | Ejemplo |
| :--- | :--- | :--- |
| Clases, Structs, Records, Enums | `PascalCase` | `MotorCombate`, `PocionCurativa` |
| Métodos y Propiedades | `PascalCase` | `RecibirDanio()`, `VidaMaxima` |
| Interfaces | `I` + `PascalCase` | `ICombate`, `IUsable` |
| Variables locales y parámetros | `camelCase` | `danioFinal`, `numeroSala` |
| Campos privados (`private`) | `_camelCase` | `_vida`, `_objetos` |
| Constantes | `PascalCase` | `NivelMaximo`, `CostoMana` |

---

## 🧪 Mini-Reto del Nivel 0

Escribe (en papel o en un pequeño programa de prueba) un fragmento que pida al jugador su **edad de héroe** por consola:
1. Usa un bucle `do-while` + `int.TryParse` hasta que ingrese un entero positivo mayor que `0`.
2. Calcula un mensaje con `switch expression`: menor a `18` → `"Aprendiz"`, entre `18` y `50` → `"Aventurero"`, mayor a `50` → `"Maestro Veterano"`.
3. Muestra el resultado usando interpolación `$"..."`.

---

## 📌 Resumen

- C# es **fuertemente tipado** y distingue entre **tipos por valor** (se copian) y **tipos por referencia** (comparten objeto en memoria).
- Las clases de nivel superior son `public`, `internal` o `file`; las **`private class`** existen como **clases anidadas** dentro de otra clase para ocultar detalles internos.
- Dominar `var`, nulables (`?`, `?.`, `??`), interpolación `$"..."`, `is`, tuplas, `switch` expressions, bucles y `TryParse` te dará una base sólida para todo lo que sigue en POO.

---

⬅️ [Volver al índice](../README.md) | ➡️ **Siguiente:** [Nivel 1 — Plan General y Diagramas](01-planificacion-y-diagramas-rpg.md)
