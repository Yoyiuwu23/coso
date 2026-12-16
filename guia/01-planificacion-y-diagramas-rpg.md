# 🗺️ Nivel 1: Cómo Empezar — Plan General y Diagramas del RPG

> **Objetivo:** Antes de escribir una sola línea de código, aprenderás a **planificar un proyecto en POO**, dividirlo en responsabilidades y dibujarlo mediante **diagramas** para tener el mapa completo en la cabeza.

---

## 1. ¿Por qué planificar antes de programar?

Cuando empiezas un juego directamente escribiendo código, suele pasar esto:
- Todo termina amontonado en un único archivo gigante (`Program.cs`).
- No sabes dónde guardar la vida del héroe, las armas o las reglas del combate.
- Cada cambio nuevo rompe algo que ya funcionaba.

En **[Programación Orientada a Objetos (POO)](# "Paradigma que organiza el código en clases y objetos que combinan datos y acciones")** primero respondes tres preguntas en papel o pizarra:
1. **¿Qué ocurre en el juego?** *(Flujo principal y mecánicas).*
2. **¿Qué "cosas" existen en ese mundo?** *(Sustantivos → Clases y Objetos).*
3. **¿Cómo se relacionan entre sí?** *(Herencia, Composición, Contratos e Interacciones).*

---

## 2. El Plan General del RPG (Paso a Paso)

Nuestro proyecto **"Las Crónicas de C#"** se divide en **5 fases ordenadas**, de lo más simple a lo más completo:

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
```

### Desglose del plan de desarrollo

| Fase | Qué construyes | Qué módulos de la guía lo explican |
| :---: | :--- | :--- |
| **1** | Molde básico de un personaje y monstruo | [Nivel 2 — Clases y Objetos](02-clases-y-objetos.md "Aprende a crear clases, constructores, propiedades y métodos") |
| **2** | Protección de vida, maná, armadura y oro | [Nivel 3 — Encapsulamiento](03-encapsulamiento.md "Aprende a proteger atributos con private, private set y validaciones") |
| **3** | Jerarquía `Personaje` → `Guerrero`, `Mago`, `Arquero` | [Nivel 4 — Herencia y Polimorfismo](04-herencia-y-polimorfismo.md "Aprende abstract, virtual, override y comportamiento dinámico") |
| **4** | Interfaces (`ICombate`, `IUsable`) + `Arma`, `Armadura`, `Pocion` | [Nivel 5 — Interfaces y Composición](05-interfaces-y-composicion.md "Aprende contratos con interfaces y composición ('tiene un')") |
| **5** | `Inventario<T>`, eventos de logros, Strategy y Factory | [Nivel 6](06-colecciones-genericos-y-eventos.md "Genéricos, LINQ y eventos") y [Nivel 7](07-arquitectura-y-patrones-rpg.md "SOLID, Strategy y Factory") |

---

## 3. Diagrama 1: Flujo General del Juego (Qué hace el programa)

Este diagrama de flujo muestra el ciclo de vida completo de una partida desde que el jugador abre la consola hasta que gana o cae en combate:

```mermaid
flowchart TD
    Inicio(["Inicio del Programa"]) --> Crear["Crear Héroe (Nombre + Clase)"]
    Crear --> Equipo["Entregar equipo inicial"]
    Equipo --> Menu{"Menú Principal"}

    Menu -->|"1. Explorar sala"| GenEnemigo["Fábrica crea Enemigo según la sala"]
    GenEnemigo --> Combate["Motor de Combate por turnos"]
    Combate -->|"Victoria"| Botin["Dar XP, Oro, Botín y avanzar sala"]
    Botin --> Menu
    Combate -->|"Huyó"| Menu
    Combate -->|"Derrota (HP = 0)"| Fin(["Fin de la partida"])

    Menu -->|"2. Inventario"| Inv["Ver, equipar Arma/Armadura o usar Poción"]
    Inv --> Menu

    Menu -->|"3. Tienda"| Tienda["Comprar ítems o forjar armadura"]
    Tienda --> Menu

    Menu -->|"4. Hoguera"| Descanso["Gastar oro y recuperar HP / Maná"]
    Descanso --> Menu

    Menu -->|"5. Salir"| Fin
```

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
        +ArmaduraNatural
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

---

## 5. Diagrama 3: Secuencia de un Turno de Combate

Un **diagrama de secuencia** muestra el orden exacto en el tiempo en que los objetos se envían mensajes durante una acción:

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

---

## 6. La Importancia de Separar cada Cosa y Cómo se Llega a esa Separación

Separar el código en carpetas y clases con un único propósito (**[Separación de Responsabilidades](# "Cada archivo o clase se ocupa de un solo tema: modelos, objetos, motor o pantalla")**) no es solo estética: es lo que evita que un proyecto se vuelva inmanejable cuando pasa de 50 a 1.000 líneas.

### ¿Por qué es tan importante separar?

- **Cambios sin efecto dominó:** Si cambias la fórmula de la armadura, solo tocas `Armadura.cs` / `Personaje.cs`; no corres riesgo de romper el menú de la tienda.
- **Reutilización real:** Si mañana quieres pasar este RPG de la **terminal** a una **app de escritorio, web o videojuego en Unity**, conservas `Interfaces/`, `Items/`, `Models/` y `Engine/` casi intactos y solo reemplazas `Program.cs`.
- **Lectura y depuración rápida:** Si hay un error en el botín de enemigos, sabes al instante que está en `Engine/FabricaEnemigos.cs`, no buscando entre cientos de líneas mezcladas.
- **Pruebas fáciles:** Puedes probar si `Pocion` cura bien o si `Inventario` respeta su límite sin tener que simular pulsaciones de teclado en la consola.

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
       └── ¿Coordina turnos o crea enemigos?      ──► Engine/
       │
       ▼
  4. Definir hacia dónde apuntan las dependencias (las reglas internas NO dependen de la consola)
```

```mermaid
flowchart LR
    CLI["Program.cs (Consola / Menús)"] --> Engine["Engine/ (MotorCombate, Fábrica)"]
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

> **Regla de oro de las flechas:** `Program.cs` conoce al motor y a los personajes, pero **`Personaje`, `Armadura` o `MotorCombate` jamás dependen de `Program.cs`**. Las piezas centrales no saben si se juegan en una terminal, en una web o en un celular.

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
| **Cambios de interfaz** | Solo consola para siempre → acoplamiento bajo suficiente | Consola hoy, Web/Unity mañana → desacopla UI y lógica mediante eventos |
| **Equipo** | Solo 1 persona aprendiendo → estructura clara en 1 proyecto `.csproj` | Varios equipos → múltiples proyectos/capas independientes |

---

## 8. Comparativa: Cómo Sería en Otras Arquitecturas (y Por Qué la Actual es Mejor)

Para entender por qué elegimos una **Arquitectura Modular por Capas en un solo proyecto**, veamos cómo quedaría este mismo RPG en los dos extremos opuestos:

### Alternativa A: Todo en un archivo / Estilo Script Plano (Sub-arquitectura)

Aquí no hay carpetas ni clases separadas por rol: `Program.cs` guarda variables sueltas (`vidaHeroe`, `vidaGoblin`, `oro`), lee el teclado, calcula el daño e imprime todo en bucles gigantes.

```text
rpg-script-plano/
└── Program.cs   (600+ líneas con menús, vida, tienda, pociones y enemigos mezclados)
```

- **¿Qué falla aquí?**
  - Para añadir una nueva clase (ej. `Paladin`) o una `Armadura` con `%`, debes abrir y tocar decenas de `if/else` repartidos por todo el archivo.
  - No puedes reutilizar el sistema de combate fuera de la consola porque cada cálculo está pegado a `Console.ReadLine()` y `Console.WriteLine()`.
  - No aprovechas la POO (polimorfismo, encapsulamiento ni contratos).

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

- **¿Qué falla para este proyecto?**
  - Para agregar algo tan sencillo como una poción nueva o el botón de forjar armadura, tendrías que crear o modificar **4 o 5 archivos distintos en proyectos separados** (Entidad, Puerto, Caso de Uso, DTO y Controlador de consola).
  - La burocracia de configuraciones e inyección de dependencias tapa lo que realmente quieres aprender aquí: **los pilares de la POO en C#**.

---

### Comparativa directa: ¿Por qué la arquitectura actual es la mejor para este RPG?

| Aspecto | Alternativa A (Script plano) | **Arquitectura Actual (Modular por Dominio)** | Alternativa B (Clean Multicapa) |
| :--- | :---: | :---: | :---: |
| **Curva para aprender POO** | ❌ Baja (no enseña POO real) | ✅ **Ideal (cada carpeta refleja un pilar POO)** | ⚠️ Alta (demasiada ceremonia) |
| **Claridad al buscar archivos** | ❌ Todo mezclado | ✅ **5 bloques intuitivos** | ⚠️ Muchos archivos puente |
| **Facilidad para añadir héroes/ítems** | ❌ Rompe `if/else` existentes | ✅ **Alta (Open/Closed y Strategy)** | ⚠️ Lenta por exceso de capas |
| **Posibilidad de crecer a futuro** | ❌ Muy difícil | ✅ **Puede escalar fácil sin reescribir lógica** | ✅ Máxima (para equipos grandes) |

**Conclusión:** La arquitectura actual está en el **punto exacto de equilibrio**: te enseña separación real de responsabilidades (lógica desacoplada de la consola mediante eventos y contratos), se entiende de un vistazo en 5 carpetas y te permite añadir clases como `Mago`, `Arquero` o `Armadura` en minutos sin burocracia empresarial innecesaria.

---

## 🧪 Mini-Reto de Planificación (Antes de programar)

Toma una hoja o un archivo de notas y diseña una nueva mecánica para tu RPG **solo con diagramas**:
1. Imagina una clase **`Mercader`** y una interfaz **`IComerciable`**.
2. Dibuja qué flecha usarías entre `Item` y `IComerciable`, y qué mensajes ocurrirían en un diagrama de secuencia cuando el `Jugador` compra una `Armadura`.

---

## 📌 Resumen

- Planificar antes de programar ahorra reescrituras y mantiene cada archivo con un propósito claro.
- Usa **diagramas de flujo** para el recorrido del jugador, **diagramas de clases** para modelar herencia/composición y **diagramas de secuencia** para entender un turno paso a paso.
- Ahora que ya tienes el plano completo del edificio, es momento de construir el primer ladrillo en código.

---

⬅️ [Nivel 0 — Fundamentos y Sintaxis](00-fundamentos-y-sintaxis-csharp.md) | ➡️ **Siguiente:** [Nivel 2 — Clases y Objetos](02-clases-y-objetos.md)
