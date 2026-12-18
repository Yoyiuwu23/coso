# 🗺️ Nivel 1: Cómo Empezar — Plan General y Diagramas del RPG

> **Objetivo:** Antes de escribir una sola línea de código, aprenderás **por qué la planificación es la mitad del éxito en POO**, cómo pasar de una idea en español a clases y responsabilidades claras, cómo dibujar **diagramas útiles** y cómo elegir la **arquitectura justa** para tu proyecto.

---

## 1. ¿Por qué planificar antes de programar?

Imagina construir una casa comprando ladrillos y levantando paredes sin haber hecho un plano: cuando ya pusiste el techo te das cuenta de que la cocina quedó sin puerta o que una tubería atraviesa la sala. **En software pasa exactamente lo mismo**, solo que las paredes son archivos `.cs` entrelazados.

Cuando empiezas un proyecto directamente escribiendo código en `Program.cs`, casi siempre ocurren estos dos problemas reales:

### Ejemplo 1: La trampa del `if / else` infinito
Empiezas con un `Guerrero` usando variables sueltas. Luego quieres añadir un `Mago` y un `Arquero`. Sin un plan previo de clases base, terminas copiando bloques `if (clase == "Guerrero") ... else if (clase == "Mago") ...` en **cinco lugares distintos**: en el combate, en la tienda, al guardar en SQLite, al subir de nivel y al dibujar la pantalla. Cada vez que agregas un personaje nuevo, tienes que cazar todos esos `if` y rezar para no olvidar ninguno.

### Ejemplo 2: Lógica atrapada en la consola
Si calculas el daño y lees el teclado dentro del mismo método (`Console.ReadLine()` mezclado con `vida -= ataque`), **jamás podrás reutilizar ese combate** en una ventana gráfica (`WinForms`), en una web o en pruebas automáticas (`xUnit`), porque todo exige que alguien teclee en la terminal.

---

### El Método de los 3 Pasos en Papel (De la idea a la POO)

En **[Programación Orientada a Objetos (POO)](# "Paradigma que organiza el código en clases y objetos que combinan datos y acciones")**, antes de abrir el editor respondes tres preguntas:
1. **¿Qué ocurre en el juego?** *(Flujo principal y mecánicas).*
2. **¿Qué "cosas" existen en ese mundo?** *(Sustantivos → Clases y Objetos).*
3. **¿Cómo se relacionan entre sí?** *(Herencia, Composición, Contratos e Interacciones).*

#### Ejemplo práctico: Traducir una frase de diseño a código

Supongamos que escribes en una libreta la idea de tu RPG:

> *"Un **Guerrero** con **vida**, **oro** y **armadura** puede **atacar** a un **Goblin**, **equipar** un **arma** o **beber** una **poción** guardada en su **inventario**."*

Analizando solo las palabras de esa oración ya descubres tu diseño inicial:

| Tipo de palabra | Qué aparece en la frase | En qué se convierte en C# |
| :--- | :--- | :--- |
| **Sustantivos (entidades)** | Guerrero, Goblin, Arma, Poción, Inventario | **Clases:** `Guerrero`, `Enemigo`, `Arma`, `Pocion`, `Inventario<T>` |
| **Sustantivos (datos)** | Vida, oro, armadura | **Propiedades:** `Vida`, `Oro`, `ArmaduraEquipada` |
| **Verbos (acciones)** | Atacar, equipar, beber | **Métodos:** `Atacar()`, `EquiparArma()`, `Usar()` |
| **Capacidades compartidas** | "Tanto el Guerrero como el Goblin combaten" | **Interfaz:** `ICombate` |

Solo con 5 minutos de análisis en papel evitaste inventar clases al azar y ya sabes exactamente qué archivos crear.

---

## 2. El Plan General del RPG (Iteraciones Paso a Paso)

Un error muy común al aprender es intentar programar todo el juego completo el primer día (héroes + inventario + SQLite + gráficos + ventana). Si algo falla, no sabes en cuál de las 20 clases está el problema y te frustras.

La forma profesional de planificar es dividir el proyecto en **fases incrementales**: al terminar **cada fase**, el programa ya compila, tiene sentido y se puede probar.

Nuestro proyecto **"Las Crónicas de C#"** se divide en **6 fases ordenadas**, de lo más simple a lo más completo:

```text
  Fase 1: Personajes base        ──► Quiénes participan (Héroes y Enemigos)
     │
     ▼
  Fase 2: Reglas y protección    ──► Evitar vida negativa, oro falso o stats rotos
     │
     ▼
  Fase 3: Clases jugables        ──► Guerrero, Mago y Arquero con habilidades únicas
     │
     ▼
  Fase 4: Equipo e inventario    ──► Armas, Armaduras (%) y Pociones dentro de una mochila
     │
     ▼
  Fase 5: Motor y arquitectura   ──► Turnos de combate, tienda, fábrica de enemigos y logros
     │
     ▼
  Fase 6: Capas Finales ──────► Gráficos, SQLite, WinForms, xUnit y 1v1 LAN/Roslyn
```

### Desglose del plan de desarrollo

| Fase | Qué construyes | Qué módulos de la guía lo explican |
| :---: | :--- | :--- |
| **1** | Molde básico de un personaje y monstruo | [Nivel 2 — Clases y Objetos](02-clases-y-objetos.md "Aprende a crear clases, constructores, propiedades y métodos") |
| **2** | Protección de vida, maná, armadura y oro | [Nivel 3 — Encapsulamiento](03-encapsulamiento.md "Aprende a proteger atributos con private, private set y validaciones") |
| **3** | Jerarquía `Personaje` → `Guerrero`, `Mago`, `Arquero` | [Nivel 4 — Herencia y Polimorfismo](04-herencia-y-polimorfismo.md "Aprende abstract, virtual, override y comportamiento dinámico") |
| **4** | Interfaces (`ICombate`, `IUsable`) + `Arma`, `Armadura`, `Pocion` | [Nivel 5 — Interfaces y Composición](05-interfaces-y-composicion.md "Aprende contratos con interfaces y composición ('tiene un')") |
| **5** | `Inventario<T>`, eventos de logros, Strategy y Factory | [Nivel 6](06-colecciones-genericos-y-eventos.md "Genéricos, LINQ y eventos") y [Nivel 7](07-arquitectura-y-patrones-rpg.md "SOLID, Strategy y Factory") |
| **6** | Pixel art, SQLite, WinForms, xUnit, PvP LAN y Retos en Vivo | [Nivel 8](08-graficos-y-animaciones-consola.md "Gráficos en consola"), [Nivel 9](09-persistencia-sqlite.md "SQLite"), [Nivel 10](10-modo-ventana-y-lanzador.md "WinForms y Lanzador"), [Nivel 11](11-testing-y-depuracion.md "Testing xUnit") y [Nivel 12](12-multijugador-local-y-lan.md "Duelos 1v1 Local y LAN") |

### Ejemplo de planificación al añadir una nueva mecánica
Cuando más adelante decidimos agregar **Armaduras con reducción `%` de daño**, el plan previo permitió saber exactamente en qué puntos tocar antes de escribir código:
1. **¿Qué es?** Un objeto equipable más → va en `Items/Armadura.cs` heredando de `Item`.
2. **¿Qué regla protege?** Su reducción nunca puede llegar al 100% (haría inmortal al héroe) → `Math.Clamp` entre `5%` y `75%`.
3. **¿Dónde se usa?** `Personaje` *tiene una* `Armadura? ArmaduraEquipada` y la aplica dentro de `RecibirDanio()`.
4. **¿Dónde se consigue?** En la tienda (`FormTienda` / `VisitarTienda`) y como botín en `FabricaEnemigos`.

Ninguna pieza se improvisó ni rompió a las demás porque encajó directo en el plan.

---

## 3. Diagrama 1: Flujo General del Juego (Qué hace el programa)

Un **diagrama de flujo** responde: *"¿Por qué pantallas o decisiones pasa el jugador desde que abre el programa hasta que termina?"*. Sirve para detectar callejones sin salida antes de programar menús.

```mermaid
flowchart TD
    Inicio(["Lanzador / Inicio"]) --> CheckDb{"¿Hay partidas en SQLite?"}
    CheckDb -->|"Sí"| Cargar["Menú Inicio: Continuar / Nueva / Eliminar"]
    CheckDb -->|"No"| Crear["Crear Héroe (Nombre + Clase)"]
    Cargar --> Menu{"Menú Principal"}
    Crear --> Equipo["Entregar equipo inicial"]
    Equipo --> Menu

    Menu -->|"1. Explorar sala"| GenEnemigo["Fábrica crea Enemigo según la sala"]
    GenEnemigo --> Combate["Motor de Combate por turnos"]
    Combate -->|"Victoria"| Botin["Dar XP, Oro, Botín, guardar y avanzar sala"]
    Botin --> Menu
    Combate -->|"Huyó"| Menu
    Combate -->|"Derrota (HP = 0)"| Fin(["Fin de la partida"])

    Menu -->|"2. Inventario"| Inv["Ver, equipar Arma/Armadura o usar Poción"]
    Inv --> Menu

    Menu -->|"3. Tienda"| Tienda["Comprar, forjar armadura o vender (60%)"]
    Tienda --> Menu

    Menu -->|"4. Hoguera"| Descanso["Gastar oro y recuperar HP / Maná"]
    Descanso --> Menu

    Menu -->|"5 / R. Animaciones"| Anim["Activar/desactivar o repetir última"]
    Anim --> Menu

    Menu -->|"6. Guardar y salir"| Fin
```

### Ejemplos de bugs que este diagrama evita antes de escribir código
- **¿Qué pasa si mueres en combate?** El flujo muestra que si `HP = 0` vas directo a *Fin de la partida* (no vuelves al menú con 0 de vida ni te autoguarda muerto en SQLite, para que puedas reintentar desde tu último guardado).
- **¿Qué pasa si huyes de una sala?** Regresas al menú **sin** recibir botín y **sin** avanzar de sala (evitas un exploit de huir infinitamente para subir de sala gratis).

---

## 4. Diagrama 2: Identificando las Clases y Relaciones (Diagrama UML)

Para diseñar en POO usamos dos preguntas clave:
- **¿"Es un"? ([Herencia](# "Una clase hija hereda datos y métodos de una clase base, como Guerrero de Personaje") / [Interfaz](# "Contrato de capacidades que una clase promete cumplir, como ICombate o IUsable")):** Un `Guerrero` *es un* `Personaje`. Una `Pocion` *es un* `Item` y *puede usarse* (`IUsable`).
- **¿"Tiene un"? ([Composición](# "Una clase guarda como propiedad otra clase cambiable, como Personaje teniendo un Arma")):** Un `Personaje` *tiene un* `Arma`, *tiene una* `Armadura` y *tiene un* `Inventario`.

```mermaid
classDiagram
    class ICombate {
        <<interface>>
        +Atacar(objetivo)
        +RecibirDanio(cantidad)
    }

    class IUsable {
        <<interface>>
        +Usar(usuario)
    }

    class Personaje {
        <<abstract>>
        +Nombre
        +Vida / VidaMaxima
        +ArmaEquipada
        +ArmaduraEquipada
        +Inventario
        +UsarHabilidadEspecial()*
    }

    class Guerrero {
        +Armadura
    }

    class Mago {
        +Mana
    }

    class Arquero {
        +ProbabilidadCritico
    }

    class Enemigo {
        +EstrategiaIA
        +DecidirTurno()
    }

    class Item {
        <<abstract>>
        +Nombre
        +Rareza
        +Precio
    }

    class Arma {
        +DanioExtra
    }

    class Armadura {
        +ReduccionPorcentaje
    }

    class Pocion {
        +PuntosCuracion
    }

    class MotorCombate {
        +EjecutarCombate(obtenerAccion)
    }

    class RepositorioPartidas {
        +GuardarPartida()
        +CargarPartida()
    }

    class AnimadorConsola {
        +AnimarAtaqueHeroe()
        +AnimarVictoria()
    }

    ICombate <|.. Personaje
    ICombate <|.. Enemigo

    Personaje <|-- Guerrero
    Personaje <|-- Mago
    Personaje <|-- Arquero

    Item <|-- Arma
    Item <|-- Armadura
    Item <|-- Pocion
    IUsable <|.. Pocion

    Personaje o-- Arma : "equipa (0..1)"
    Personaje o-- Armadura : "equipa (0..1)"
    Personaje *-- Item : "guarda en Inventario"
    MotorCombate ..> ICombate : "coordina"
    RepositorioPartidas ..> Personaje : "persiste en SQLite"
    AnimadorConsola ..> Personaje : "dibuja sprites"
```

### Cómo leer las flechas del diagrama
- **Triángulo cerrado (`<|--`):** Herencia (*"es un"*). `Guerrero` hereda todo lo común de `Personaje`.
- **Triángulo punteado (`<|..`):** Implementación de interfaz (*"cumple el contrato"*). Tanto `Personaje` como `Enemigo` cumplen `ICombate`.
- **Rombo (`o--` / `*--`):** Composición / Agregación (*"tiene un"*). El héroe lleva un arma, una armadura y varios objetos en su inventario.

### Dos decisiones de diseño explicadas con este diagrama
1. **¿Por qué `Enemigo` NO hereda de `Personaje`?**
   Un `Enemigo` no tiene `Inventario`, no gana experiencia, no sube de nivel ni visita la tienda. Si heredara de `Personaje`, arrastraría propiedades que no necesita. En cambio, ambos firman **`ICombate`**: así pueden atacarse mutuamente sin compartir lo que no tienen en común.
2. **¿Por qué `Pocion` implementa `IUsable` pero `Arma` y `Armadura` no?**
   Porque una poción se *consume al usarse* (`Usar(usuario)`), mientras que un arma o una armadura se *equipan*. Separar esa capacidad con una interfaz evita tener un menú de "Usar" que intente beber una espada.

---

## 5. Diagrama 3: Secuencia de un Turno de Combate

Un **diagrama de secuencia** muestra el orden exacto en el tiempo en que los objetos se envían mensajes durante una acción. Es clave para no confundir quién calcula el daño y quién modifica la vida:

```mermaid
sequenceDiagram
    actor Jugador
    participant Motor as MotorCombate
    participant Heroe as Héroe (Personaje)
    participant Enemigo as Enemigo

    Jugador->>Motor: Elige "2. Habilidad especial"
    Motor->>Heroe: UsarHabilidadEspecial(Enemigo)
    Heroe->>Enemigo: RecibirDanio(danio)
    Enemigo-->>Heroe: Daño real aplicado
    Heroe-->>Motor: Mensaje + daño

    alt Enemigo sigue vivo
        Motor->>Enemigo: DecidirTurno(Heroe)
        Enemigo->>Heroe: RecibirDanio(ataque)
        Heroe-->>Enemigo: Daño tras Armadura (%)
        Enemigo-->>Motor: Acción realizada
    else Enemigo derrotado (HP = 0)
        Motor->>Heroe: GanarOro + GanarExperiencia
        Motor-->>Jugador: Mostrar victoria y Logro
    end
```

### Ejemplo paso a paso sobre la secuencia
Observa una regla vital que este diagrama deja clarísima:
- `MotorCombate` **nunca** escribe `enemigo.Vida -= 25`.
- En su lugar, `Heroe` le dice a `Enemigo`: **`RecibirDanio(danio)`**, y `Enemigo` es responsable de descontar su propia vida.
- Cuando es turno del enemigo, `Enemigo` le dice a `Heroe`: **`RecibirDanio(ataque)`**, y es el propio `Heroe` quien aplica la reducción `%` de su `ArmaduraEquipada` (y si es `Guerrero`, además su armadura natural).

Así cada objeto protege sus propias reglas sin que el motor tenga que conocer detalles internos.

---

## 6. La Importancia de Separar cada Cosa y Cómo se Llega a esa Separación

Separar el código en carpetas y clases con un único propósito (**[Separación de Responsabilidades](# "Cada archivo o clase se ocupa de un solo tema: modelos, objetos, motor o pantalla")**) no es solo estética: es lo que evita que un proyecto se vuelva inmanejable cuando pasa de 50 a 1.000 líneas.

### ¿Por qué es tan importante separar? (Con ejemplos reales de este proyecto)

- **Cambios sin efecto dominó:**
  *Ejemplo:* Si mañana cambias la fórmula de `Armadura.AplicarReduccion()` o el tope del 75%, solo editas `Items/Armadura.cs`; ni la tienda (`Program.cs`), ni el SQLite (`RepositorioPartidas.cs`), ni los gráficos (`AnimadorConsola.cs`) tienen que enterarse.
- **Reutilización real (Consola → Ventana gráfica sin reescribir):**
  *Ejemplo:* Gracias a separar la lógica del juego de `Program.cs`, pudimos crear todo el **Modo Ventana (`ejercicio-final-ventana/`)** en WinForms reutilizando al 100% los mismos héroes, armas, armaduras, sprites y base SQLite sin duplicar una sola fórmula de combate.
- **Pruebas unitarias rápidas sin simular teclado:**
  *Ejemplo:* Como `MotorCombate` no llama a `Console.ReadLine()` directamente, el proyecto `tests/RpgConsola.Tests` puede simular un combate completo con `Queue<string?>` en **milisegundos**.
- **Lectura y depuración inmediata:**
  *Ejemplo:* Si aparece un error al guardar oro en disco, sabes al segundo que está en `Data/RepositorioPartidas.cs`, no buscando entre cientos de líneas de menús.

---

### ¿Cómo se llega paso a paso a esta separación?

No se adivina al azar; se llega aplicando **4 filtros mentales** sobre las piezas del juego:

```text
  1. Listar todo lo que hace el juego
       │
       ▼
  2. Separar "Reglas del juego" vs. "Pantalla / Teclado"  ──► Saca Program.cs aparte
       │
       ▼
  3. Agrupar lo que cambia por la misma razón:
       ├── ¿Define qué debe saber hacer algo?      ──► Interfaces/
       ├── ¿Es un objeto equipable o consumible?   ──► Items/
       ├── ¿Es un ser vivo o contenedor con datos? ──► Models/
       ├── ¿Coordina turnos o crea enemigos?      ──► Engine/
       ├── ¿Guarda o lee de base de datos?         ──► Data/
       └── ¿Dibuja sprites y animaciones?          ──► UI/
       │
       ▼
  4. Definir hacia dónde apuntan las dependencias (las reglas internas NO dependen de la pantalla)
```

#### Ejemplo práctico de cómo aplicar los 4 filtros
Supón que tienes este problema inicial: *"Quiero un cofre que al abrirse dé una poción, lo guarde en la mochila del jugador, imprima una animación en pantalla y lo guarde en SQLite"*.
En lugar de meter todo en una función `AbrirCofre()`, aplicas los filtros:
1. La **poción** es un objeto consumible → `Items/Pocion.cs`.
2. Guardar en la **mochila** es regla del contenedor → `Models/Inventario.cs` (`Agregar`).
3. **Animar** en pantalla es visualización → `UI/AnimadorConsola.cs`.
4. **Guardar** en SQLite es persistencia → `Data/RepositorioPartidas.cs`.
5. **Orquestar** esos pasos cuando el jugador pulsa una tecla → `Program.cs` (o `FormJuego.cs` en ventana).

```mermaid
flowchart LR
    CLI["Program.cs / RpgVentana (UI)"] --> Engine["Engine/ (MotorCombate, Fábrica)"]
    CLI --> Data["Data/ (RepositorioPartidas SQLite)"]
    CLI --> Vis["UI/ (AnimadorConsola)"]
    CLI --> Models["Models/ (Héroes, Enemigo, Inventario)"]
    Engine --> Models
    Engine --> Interfaces["Interfaces/ (ICombate, IUsable)"]
    Data --> Models
    Data --> Items["Items/ (Item, Arma, Armadura, Poción)"]
    Vis --> Models
    Models --> Items
    Models --> Interfaces
    Items --> Interfaces
```

> **Regla de oro de las flechas:** `Program.cs` y `RpgVentana` conocen al motor y a los personajes, pero **`Personaje`, `Armadura` o `MotorCombate` jamás dependen de la consola ni de WinForms**. Las piezas centrales no saben si se juegan en una terminal, en una ventana o en un servidor web.

```text
ejercicio-final/
├── Interfaces/   ──► Contratos puros (ICombate, IUsable)
├── Items/        ──► Objetos del mundo (Item, Arma, Armadura, Pocion)
├── Models/       ──► Entidades y datos (Personaje, Héroes, Enemigo, Inventario)
├── Engine/       ──► Reglas y orquestación (MotorCombate, FabricaEnemigos)
├── Data/         ──► Persistencia en base de datos SQLite (RepositorioPartidas)
├── UI/           ──► Gráficos y animaciones monocromas (AnimadorConsola)
└── Program.cs    ──► Interfaz por consola (Menús y lectura de teclado)
```

---

## 7. ¿Cómo Elegir la Arquitectura Correcta?

No existe una única arquitectura "perfecta para todo": elegir mal suele fallar por dos extremos opuestos — **desorden total** (arquitectura demasiado simple) o **sobre-ingeniería** (arquitectura demasiado pesada para el tamaño del proyecto).

Para elegir bien, evalúa estos **4 criterios** antes de crear carpetas:

| Criterio | Si la respuesta es "Poco / Pequeño" | Si la respuesta es "Mucho / Grande" |
| :--- | :--- | :--- |
| **Tamaño y vida del proyecto** | Script rápido de un día → vale algo simple | Proyecto vivo que crecerá por meses → modulariza por dominio |
| **Cantidad de reglas** | Pocos cálculos → basta agrupar funciones | Múltiples clases, ítems, IA y eventos → separa modelos y motor |
| **Cambios de interfaz** | Solo consola para siempre → acoplamiento bajo suficiente | Consola hoy, Ventana/Web mañana → desacopla UI y lógica |
| **Equipo** | Solo 1–3 personas → estructura clara en 1 solución sencilla | Varios equipos → múltiples proyectos/capas independientes |

### Dos casos reales de decisión y señales de alerta

- **Caso 1 (Game Jam de 48 horas):** Si solo quieres probar una idea en un fin de semana y tirarla, una arquitectura de 1 o 2 archivos está bien; crear 4 proyectos y DTOs te hará perder el evento.
- **Caso 2 (Proyecto educativo vivo como este RPG):** Empezó en consola, luego sumó armaduras, animaciones, SQLite, pruebas `xUnit` y modo ventana WinForms. La **Arquitectura Modular por Dominio** permitió sumar todo eso sin reescribir las clases base.
- **Señales de alarma durante el desarrollo:**
  - *Señal de sub-arquitectura:* *"Mi `Program.cs` ya tiene 600 líneas y me da miedo tocarlo porque rompo otra parte."*
  - *Señal de sobre-ingeniería:* *"Para agregar una simple `Pocion` tuve que crear 5 archivos puente en 4 proyectos distintos."*

---

## 8. Comparativa: Cómo Sería en Otras Arquitecturas (y Por Qué la Actual es Mejor)

Para verlo con código real, compáremos cómo quedaría **ejecutar la habilidad especial del héroe en combate** en los tres estilos:

### Alternativa A: Todo en un archivo / Estilo Script Plano (Sub-arquitectura)

Aquí no hay carpetas ni clases separadas por rol: `Program.cs` guarda variables sueltas (`vidaHeroe`, `tipoHeroe`, `manaHeroe`, `oro`) y calcula todo dentro de `if/else` mezclados con `Console.WriteLine`.

```text
rpg-script-plano/
└── Program.cs   (600+ líneas con menús, vida, tienda, pociones y enemigos mezclados)
```

```csharp
// Así se vería la habilidad especial en un script plano (rígido y acoplado):
if (claseHeroe == "Guerrero")
{
    int danio = (int)(ataqueHeroe * 1.8);
    vidaEnemigo -= danio;
    Console.WriteLine($"Guerrero hace {danio}");
}
else if (claseHeroe == "Mago")
{
    if (manaHeroe >= 20) { manaHeroe -= 20; vidaEnemigo -= ataqueHeroe * 3; ... }
}
else if (claseHeroe == "Arquero")
{
    // Otro bloque gigante más...
}
```

- **¿Qué falla aquí?**
  - Para añadir una nueva clase (ej. `Paladin`) o una `Armadura` con `%`, debes abrir y tocar decenas de `if/else` repartidos por todo el archivo.
  - No puedes reutilizar este combate en el **Modo Ventana** ni en **xUnit** porque los datos están atados a variables locales y a la consola.

---

### Alternativa B: Clean Architecture Empresarial Multicapa (Sobre-ingeniería)

Es la arquitectura estándar para sistemas bancarios o APIs grandes en producción, dividida en múltiples proyectos `.csproj` separados con interfaces de repositorio, casos de uso (*UseCases*), mapeadores y [DTOs](# "Data Transfer Objects: clases simples creadas solo para transportar datos entre capas").

```text
RpgCleanArchitecture.sln
├── Rpg.Domain/          (Entidades puras, Value Objects, Eventos de dominio)
├── Rpg.Application/     (Casos de uso: AtacarCommand, ComprarItemHandler, DTOs, Puertos)
├── Rpg.Infrastructure/  (Repositorios en memoria/BD, Persistencia JSON, Loggers)
└── Rpg.ConsoleUI/       (Inyección de dependencias, Menús, Presentadores)
```

```csharp
// Así sería solo invocar un ataque con Clean Architecture completa:
public record AtacarCommand(Guid HeroeId, Guid EnemigoId, bool UsarEspecial);
public class AtacarCommandHandler(IRepositorioCombate repo, IBusEventos bus)
{
    public async Task<ResultadoAtaqueDto> Handle(AtacarCommand cmd) { ... }
}
// Y luego mapear ResultadoAtaqueDto -> ViewModel en Rpg.ConsoleUI...
```

- **¿Qué falla para este proyecto?**
  - Para agregar algo tan sencillo como una poción nueva o el botón de forjar armadura, tendrías que crear o modificar **4 o 5 archivos distintos en proyectos separados** (Entidad, Puerto, Caso de Uso, DTO y Controlador).
  - La burocracia de configuraciones e inyección de dependencias tapa lo que realmente quieres aprender aquí: **los pilares de la POO en C#**.

---

### Nuestra Elección: Arquitectura Modular por Dominio (El punto justo)

```csharp
// En nuestro proyecto, el motor simplemente usa polimorfismo sin saber la clase concreta:
var (mensaje, danio) = heroe.UsarHabilidadEspecial(enemigo);
```

| Aspecto | Alternativa A (Script plano) | **Arquitectura Actual (Modular por Dominio)** | Alternativa B (Clean Multicapa) |
| :--- | :---: | :---: | :---: |
| **Curva para aprender POO** | ❌ Baja (no enseña POO real) | ✅ **Ideal (cada carpeta refleja un pilar POO)** | ⚠️ Alta (demasiada ceremonia) |
| **Claridad al buscar archivos** | ❌ Todo mezclado | ✅ **Carpetas intuitivas por dominio** | ⚠️ Muchos archivos puente |
| **Facilidad para añadir héroes/ítems** | ❌ Rompe `if/else` existentes | ✅ **Alta (Open/Closed y Strategy)** | ⚠️ Lenta por exceso de capas |
| **Reutilización (Consola + WinForms + Tests)** | ❌ Imposible sin reescribir | ✅ **100% reutilizable** | ✅ Máxima |

**Conclusión:** La arquitectura actual está en el **punto exacto de equilibrio**: te enseña separación real de responsabilidades (lógica desacoplada de la consola y reutilizada en WinForms, SQLite y `xUnit`), se entiende de un vistazo y te permite añadir clases como `Mago`, `Arquero` o `Armadura` en minutos sin burocracia empresarial innecesaria.

---

## ✅ Checklist de Planificación Para Tu Próximo Proyecto

Antes de crear código en cualquier proyecto futuro, responde estas 6 preguntas:
1. ¿Cuál es el recorrido principal del usuario de inicio a fin? *(Diagrama de flujo).*
2. ¿Qué sustantivos serán mis **clases** y qué verbos serán sus **métodos**?
3. ¿Qué relaciones son **"es un"** (herencia/interfaz) y cuáles **"tiene un"** (composición)?
4. ¿Qué reglas jamás pueden romperse? *(Invariantes a encapsular).*
5. ¿Qué parte es **regla del negocio/juego** y qué parte es **pantalla o base de datos**?
6. ¿Cuál es la arquitectura mínima que mantiene el orden sin caer en sobre-ingeniería?

---

## 🧪 Mini-Reto de Planificación (Antes de programar)

Toma una hoja o un archivo de notas y diseña una nueva mecánica para tu RPG **solo con diagramas**:
1. Imagina una clase **`Mercader`** y una interfaz **`IComerciable`**.
2. Dibuja qué flecha usarías entre `Item` y `IComerciable`, y qué mensajes ocurrirían en un diagrama de secuencia cuando el `Jugador` compra una `Armadura`.

---

## 📌 Resumen

- Planificar antes de programar ahorra reescrituras, evita `if/else` gigantes y mantiene cada archivo con un propósito claro.
- Usa **diagramas de flujo** para el recorrido del jugador, **diagramas de clases** para modelar herencia/composición y **diagramas de secuencia** para entender un turno paso a paso.
- Separar la lógica de la interfaz gráfica/consola te permite evolucionar el proyecto (como pasar de consola a **WinForms** o añadir **SQLite** y **tests**) sin romper lo que ya funciona.

---

⬅️ [Nivel 0 — Fundamentos y Sintaxis](00-fundamentos-y-sintaxis-csharp.md) | ➡️ **Siguiente:** [Nivel 2 — Clases y Objetos](02-clases-y-objetos.md)
