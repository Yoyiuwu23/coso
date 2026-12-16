# 📘 Nivel 0: Fundamentos de C# — Tipos de Datos, Clases Públicas/Privadas y Sintaxis

> **Objetivo:** Dominar los pilares del lenguaje C# (tipos de datos, visibilidad de clases y sintaxis esencial) antes o durante tu recorrido por la POO con temática RPG.

---

## 1. Tipos de Datos en C#

C# es un lenguaje **[fuertemente tipado](# "Cada variable tiene un tipo fijo validado al compilar; evita mezclar texto con números por accidente")**: cada variable tiene un tipo definido y el compilador verifica que no mezcles tipos incompatibles (por ejemplo, no puedes guardar `"Goblin"` dentro de un `int`).

### 1.1 Tipos integrados más usados

| Tipo | Categoría | Qué guarda | Ejemplo RPG |
| :--- | :--- | :--- | :--- |
| `int` | Entero (32 bits) | Números enteros (`-2,147,483,648` a `2,147,483,647`) | `int vida = 100;` |
| `long` | Entero grande (64 bits) | Enteros muy grandes (sufijo `L`) | `long xpTotal = 5_000_000L;` |
| `byte` | Entero pequeño (8 bits) | Valores de `0` a `255` | `byte nivel = 15;` |
| `double` | Decimal (64 bits) | Decimales generales (alta velocidad) | `double probCritico = 0.25;` |
| `float` | Decimal (32 bits) | Decimales ligeros (sufijo `f`, muy usado en Unity) | `float velocidad = 4.5f;` |
| `decimal` | Decimal exacto (128 bits) | Precisión exacta para dinero/economía (sufijo `m`) | `decimal precio = 19.95m;` |
| `bool` | Booleano | Solo `true` o `false` | `bool estaVivo = true;` |
| `char` | Carácter | Un único carácter entre comillas simples `' '` | `char rango = 'S';` |
| `string` | Cadena de texto | Texto entre comillas dobles `" "` (inmutable) | `string nombre = "Aldric";` |

> **Consejo:** Puedes usar guiones bajos `_` como separador visual en números grandes: `int oro = 1_000_000;`.

---

### 1.2 Tipos por Valor vs. Tipos por Referencia

Una distinción fundamental en C# es cómo se copian y almacenan los datos en memoria:

- **[Tipos por valor](# "Guardan el dato directamente; copiar la variable duplica el valor en memoria") (`int`, `double`, `bool`, `char`, `enum`, `struct`):**
  Al asignar una variable a otra, se **copia el valor**. Cambiar una no afecta a la otra.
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
  *(Nota: `string` es un tipo por referencia, pero es **inmutable**; cada vez que lo modificas se crea una nueva cadena).*

---

### 1.3 Inferencia de tipos (`var`), Constantes (`const` / `readonly`) y Anulables (`?`)

```csharp
var nombreHeroe = "Lyra";         // Inferido como string
var ataque = 18;                  // Inferido como int
var mochila = new List<string>();

const int NivelMaximo = 99;
public readonly string IdPartida = Guid.NewGuid().ToString();

int? bonusTemporal = null;
string? tituloEspecial = null;

int longitud = tituloEspecial?.Length ?? 0;
tituloEspecial ??= "Aventurero";
```

**¿Qué hace este bloque?**
- `var` ahorra escribir tipos largos, pero `nombreHeroe` sigue siendo estrictamente `string` (no puedes luego asignarle `123`).
- `const` fija reglas globales inmutables en compilación; `readonly` fija datos por instancia (como el ID de una partida al crearse).
- `?.`, `??` y `??=` protegen tu programa contra [`NullReferenceException`](# "Error en ejecución que ocurre al intentar usar una propiedad o método de una variable que vale null") cuando un dato opcional aún no existe.

### 1.4 Conversiones de tipos (Casting y Parsing)

```csharp
int entero = 15;
double decimalAuto = entero; // Conversión implícita: 15.0

double danioCalculado = 18.7;
int danioEntero = (int)danioCalculado; // Cast explícito: trunca a 18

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
- `(int)` fuerza la conversión truncando la parte decimal (si quieres redondear, usa `(int)Math.Round(danioCalculado)`).
- `int.TryParse(..., out int opcion)` evita que el juego explote si el jugador escribe `"hola"` en lugar de un número en el menú.

---

## 2. Clases Públicas, Privadas e Internas (Modificadores de Acceso)

En C#, la visibilidad controla **desde dónde** se puede ver y usar una clase o sus miembros (campos, propiedades y métodos).

### 2.1 Regla clave: Clases de nivel superior vs. Clases anidadas

Esta es una de las dudas más comunes al aprender C#:

1. **[Clases de nivel superior](# "Clases declaradas directo en un namespace; nunca pueden ser private ni protected")** (declaradas directamente dentro de un `namespace`):
   - Solo pueden ser **`public`**, **`internal`** (el valor por defecto si no escribes nada) o **`file`** (desde C# 11, visible solo dentro del mismo archivo `.cs`).
   - **NO** pueden ser `private` ni `protected`, porque si una clase suelta fuera `private`, ¡nadie podría verla ni usarla jamás!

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
1. **`public class Personaje`**: Es la ficha principal del héroe; cualquier parte del proyecto (o de otros proyectos) puede instanciarla y llamar a `AplicarVeneno(...)`.
2. **`private class EfectoTemporal`**: Vive escondida dentro de `Personaje`. Cuando llamas `AplicarVeneno`, `Personaje` crea internamente un `EfectoTemporal` y lo añade a su lista `_efectos`, sin que el resto del programa pueda manipularla ni verla.
3. **`internal class BalanceadorInterno`**: Funciona en todo tu proyecto `RpgDemo`, pero queda oculta si alguien importa tu código como librería externa.
4. **`file class AyudanteLocal`**: Únicamente existe para el código escrito dentro de ese mismo archivo `.cs`, evitando colisiones de nombres con otros archivos.

### 2.2 Tabla resumen de modificadores de acceso

| Modificador | ¿Válido en clase de nivel superior? | ¿Válido en clase anidada o miembro? | Alcance / Visibilidad |
| :--- | :---: | :---: | :--- |
| `public` | ✅ Sí | ✅ Sí | Accesible desde cualquier código (mismo proyecto u otros). |
| `internal` | ✅ Sí *(defecto)* | ✅ Sí | Accesible solo dentro del mismo proyecto (ensamblado). |
| `private` | ❌ No | ✅ Sí *(defecto en miembros)* | Accesible únicamente dentro de la clase donde se declara. |
| `protected` | ❌ No | ✅ Sí | Accesible dentro de la propia clase y en sus clases hijas. |
| `protected internal` | ❌ No | ✅ Sí | Accesible en el mismo proyecto **o** desde clases hijas en otros proyectos. |
| `private protected` | ❌ No | ✅ Sí | Accesible solo en clases hijas **dentro** del mismo proyecto. |
| `file` | ✅ Sí (C# 11+) | ❌ No | Visible únicamente dentro del archivo `.cs` actual. |

> **Regla práctica de diseño:** Haz `public` únicamente el contrato que otras partes del juego necesitan usar; mantén `private` los detalles internos (`_vida`, clases auxiliares anidadas, helpers) e `internal` las herramientas propias del motor.

---

## 3. Sintaxis Esencial del Lenguaje C#

### 3.1 Estructura de un archivo `.cs`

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
**¿Qué hace este archivo?** Define una clase `Cofre` dentro de la "carpeta lógica" `RpgConsola.Ejemplos` cuya única propiedad `Oro` vale siempre `50` y no puede reasignarse desde fuera.

- Todas las sentencias terminan en **punto y coma (`;`)**.
- Los bloques de código se delimitan con **llaves (`{ ... }`)**.
- C# distingue **mayúsculas de minúsculas** ([*case-sensitive*](# "Vida y vida son dos nombres completamente distintos para C#")): `Vida` y `vida` son identificadores distintos.

---

### 3.2 Cadenas de texto (Interpolación y Multilínea)

```csharp
string heroe = "Thorin";
int hp = 95;

string estado = $"Héroe: {heroe} | Vida: {hp} HP";
string rutaGuardado = @"C:\Juegos\Rpg\partida1.json";

string banner = """
    =====================
      BIENVENIDO AL RPG
    =====================
    """;
```
**¿Qué hace?** Muestra las 3 formas de crear textos según lo que necesites: combinar variables (`$"..."`), rutas con `\` (`@"..."`) o bloques largos de varias líneas (`"""..."""`).

---

### 3.3 Operadores más frecuentes

| Categoría | Operadores | Ejemplo |
| :--- | :--- | :--- |
| Aritméticos | `+`, `-`, `*`, `/`, `%` (módulo/residuo) | `int resto = 10 % 3; // 1` |
| Asignación compuesta | `+=`, `-=`, `*=`, `/=`, `++`, `--` | `vida -= 15; nivel++;` |
| Comparación | `==`, `!=`, `<`, `>`, `<=`, `>=` | `if (vida <= 0)` |
| Lógicos | `&&` (Y), `\|\|` (O), `!` (NO) | `if (estaVivo && mana >= 20)` |
| Ternario | `condicion ? siTrue : siFalse` | `string msg = estaVivo ? "Vivo" : "Caído";` |
| Nulos | `?.`, `??`, `??=`, `is null`, `is not null` | `int extra = arma?.DanioExtra ?? 0;` |

---

### 3.4 Control de flujo: Condicionales y Bucles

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

#### Bucles (`for`, `foreach`, `while`, `do-while`)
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
Usa `break;` para salir inmediatamente de un bucle y `continue;` para saltar a la siguiente iteración.

---

### 3.5 Métodos, Parámetros y Expresiones Lambda (`=>`)

```csharp
public int CalcularDanio(int ataqueBase, double multiplicador = 1.0)
{
    return (int)Math.Round(ataqueBase * multiplicador);
}

int danio = CalcularDanio(ataqueBase: 16, multiplicador: 1.5); // 24

public bool EsCritico(double tirada) => tirada < 0.25;
public void MostrarSaludo(string nombre) => Console.WriteLine($"¡Hola, {nombre}!");
```
**¿Qué hace este bloque?** Muestra cómo definir funciones que calculan y devuelven un valor (`int`, `bool`) frente a acciones sin retorno (`void`), y cómo la flecha `=>` abrevia métodos de una sola instrucción.

---

### 3.6 Manejo de Excepciones (`try / catch / finally`)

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

Para lanzar tu propia validación en un constructor o método usa `throw`:

```csharp
if (vidaMaxima <= 0)
    throw new ArgumentOutOfRangeException(nameof(vidaMaxima), "La vida debe ser mayor a 0.");
```
**¿Qué hace?** `try/catch/finally` intercepta errores esperables sin cerrar el juego; `throw` sirve para rechazar datos inválidos antes de que corrompan un objeto.

---

### 3.7 Convenciones de Nombres Estándar en C#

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

## 📌 Resumen

- C# es **fuertemente tipado** y distingue entre **tipos por valor** (se copian) y **tipos por referencia** (comparten objeto en memoria).
- Las clases de nivel superior son `public`, `internal` o `file`; las **`private class`** existen como **clases anidadas** dentro de otra clase para ocultar detalles internos.
- Dominar `var`, nulables (`?`, `?.`, `??`), interpolación `$"..."`, `switch` expressions, `foreach` y `TryParse` te dará una base sólida para todo lo que sigue en POO.

---

⬅️ [Volver al índice](../README.md) | ➡️ **Siguiente:** [Nivel 1 — Plan General y Diagramas](01-planificacion-y-diagramas-rpg.md)
