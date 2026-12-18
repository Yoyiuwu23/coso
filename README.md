# ⚔️ Guía de Aprendizaje de POO en C# — Edición RPG

**Versión:** `3.7.0` | **Autor:** Rodrigo Sanzana | ![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg?style=flat-square)

Bienvenido a esta guía práctica y progresiva para aprender **[Programación Orientada a Objetos (POO)](# "Paradigma donde modelas el código como objetos con datos (propiedades) y acciones (métodos)")** en **C#**, diseñada desde cero hasta conceptos avanzados usando como hilo conductor el desarrollo de un **juego de rol (RPG) por línea de comandos y modo ventana**.

Cada módulo introduce conceptos nuevos de POO aplicados directamente a mecánicas de RPG (héroes, [inventario](# "Contenedor genérico con límite de capacidad para guardar armas, armaduras y pociones"), combate por turnos, hechizos, jefes, [eventos](# "Notificaciones desacopladas que avisan cuando ocurre algo importante, como derrotar a un enemigo") y persistencia SQLite) y culmina en un **proyecto final interactivo** con retos prácticos y pruebas automáticas.

> 💡 **Consejo de lectura:** Pasa el cursor sobre cualquier término resaltado como enlace (ejemplo: [encapsulamiento](# "Ocultar detalles internos y validar cambios para evitar estados imposibles como vida negativa")) para ver una confirmación rápida de qué significa.

---

## 🧰 Tecnologías Usadas

| Tecnología                | Shield                                                                                                                            | Uso en el proyecto                                                                    |
| :------------------------- | :-------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------ |
| **C# 12**            | ![C#](https://img.shields.io/badge/C%23-12-512BD4?style=for-the-badge&logo=csharp&logoColor=white)                                | Lenguaje principal de la guía de POO y del proyecto RPG                              |
| **.NET 8 SDK**       | ![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)                           | Compilación, ejecución por consola (`net8.0`) y biblioteca estándar              |
| **LINQ**             | ![LINQ](https://img.shields.io/badge/LINQ-Collections-0078D4?style=for-the-badge&logo=dotnet&logoColor=white)                     | Consultas de filtrado, ordenamiento y suma en el inventario genérico                 |
| **SQLite**           | ![SQLite](https://img.shields.io/badge/SQLite-Microsoft.Data.Sqlite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)       | Persistencia local de héroes, inventario, equipo y progreso de salas                 |
| **WinForms**         | ![WinForms](https://img.shields.io/badge/WinForms-GUI%20%26%20Launcher-0078D4?style=for-the-badge&logo=windows&logoColor=white) | Lanzador gráfico, modo ventana y arena 1v1 PvP                                       |
| **Sockets TCP/UDP**  | ![TCP/UDP](https://img.shields.io/badge/Sockets-TCP%20%2F%20UDP%20LAN-2E8B57?style=for-the-badge&logo=dotnet&logoColor=white)   | Descubrimiento UDP en WiFi y duelos 1v1 LAN por JSON sobre TCP                        |
| **Roslyn**           | ![Roslyn](https://img.shields.io/badge/Roslyn-C%23%20Compiler-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)           | Compilación dinámica en memoria de los retos guardados por personaje                |
| **xUnit**            | ![xUnit](https://img.shields.io/badge/xUnit-Testing-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)                       | Pruebas unitarias automatizadas para el motor, red LAN, Roslyn y los 6 retos `TODO` |
| **Markdown / Markdig** | ![Markdown](https://img.shields.io/badge/Markdown-GFM%20%2B%20Markdig-000000?style=for-the-badge&logo=markdown&logoColor=white) | Documentación progresiva y visor gráfico integrado en el Lanzador |
| **Mermaid**          | ![Mermaid](https://img.shields.io/badge/Mermaid-Diagramas-FF3670?style=for-the-badge&logo=mermaid&logoColor=white)                | Diagramas de flujo, UML de clases y secuencia en el Nivel 1                           |
| **PowerShell / CLI** | ![PowerShell](https://img.shields.io/badge/PowerShell-CLI-5391FE?style=for-the-badge&logo=powershell&logoColor=white)             | Interfaz de línea de comandos para jugar y compilar el RPG                           |

---

## 🗺️ Mapa de Aprendizaje

Avanza en orden del nivel 0 al 13 y finaliza completando el juego:

|  Nivel  | Módulo                                                                                                                                                                             | Conceptos de POO y C#                                                                                                                                                                                                                                                                                                                                                               | Temática RPG                                                            |
| :------: | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :----------------------------------------------------------------------- |
| 📊 Intro | [¿Por Qué C# y No Otro Lenguaje?](guia/POR_QUE_CSHARP.md "Estadísticas de mercado 2024–2025, ventajas y desventajas de C# frente a C++, GDScript, Lua, Java, TypeScript y Rust")    | Comparativa estadística (Steam, Stack Overflow, Godot), GC vs manual, ventajas y límites                                                                                                                                                                                                                                                                                          | Contexto de industria antes de empezar el curso                          |
|   📘 0   | [00 - Fundamentos y Sintaxis de C#](guia/00-fundamentos-y-sintaxis-csharp.md "Tipos primitivos, división entera, valor vs. referencia, modificadores de acceso y sintaxis base de C#") | [Tipos de datos](# "Define qué clase de dato guarda una variable: número, texto, booleano, etc.") ([valor](# "Se copia el dato al asignar: int, bool, double") vs. [referencia](# "Se copia la dirección al mismo objeto en memoria: class, List")), `public`/`private`/`internal`, tuplas, `is`, sintaxis base                                                                      | Bases del lenguaje aplicadas a estadísticas y efectos RPG               |
|  🗺️ 1  | [01 - Plan General y Diagramas](guia/01-planificacion-y-diagramas-rpg.md "Plan por fases, diagramas UML, separación de responsabilidades y elección de arquitectura")                 | Planificación por fases, [diagramas UML](# "Mapas visuales para diseñar clases, herencia, composición y flujos antes de programar"), [separación de responsabilidades](# "Dividir UI, modelos, objetos y motor para que un cambio no rompa el resto")                                                                                                                                   | Diseño completo del RPG y comparativa de arquitecturas                  |
|   🟢 2   | [02 - Clases y Objetos](guia/02-clases-y-objetos.md "Moldes, instancias con new, constructores, propiedades y static")                                                                  | [Clases](# "El molde o plano que define datos y acciones") e [instancias](# "Un objeto concreto creado en memoria a partir de una clase usando 'new'"), propiedades, [constructores](# "Método especial que inicializa el objeto al nacer"), `this`, métodos                                                                                                                                | Creando tu primer Héroe y sus estadísticas                             |
|   🟢 3   | [03 - Encapsulamiento](guia/03-encapsulamiento.md "Ocultar estado interno y validar reglas para impedir valores imposibles")                                                            | `public`, `private`, `protected`, `private set`, validación, [invariantes](# "Reglas que SIEMPRE deben cumplirse, como Vida entre 0 y VidaMaxima")                                                                                                                                                                                                                             | Protegiendo la vida (HP), el maná y el oro                              |
|   🟡 4   | [04 - Herencia y Polimorfismo](guia/04-herencia-y-polimorfismo.md "Reutilizar código en subclases y ejecutar comportamientos dinámicos sin if/else")                                  | [Herencia](# "Relación 'es un': Guerrero hereda propiedades y métodos de Personaje"), `base`, `abstract`, `virtual`, `override`, `sealed`, [polimorfismo](# "Llamar al mismo método en distintos objetos y que cada uno ejecute su propia versión")                                                                                                                           | Clases de personaje: Guerrero, Mago, Arquero y Enemigos                  |
|   🟡 5   | [05 - Interfaces y Composición](guia/05-interfaces-y-composicion.md "Contratos de capacidades y piezas intercambiables en tiempo de ejecución")                                       | [Interfaces](# "Contrato que obliga a implementar métodos/propiedades sin heredar de una clase padre"), [composición](# "Relación 'tiene un': un Personaje tiene un Arma y una Armadura cambiables"), `enum`, `record`                                                                                                                                                               | Equipamiento, pociones, armas, armaduras y habilidades compartidas       |
|   🔴 6   | [06 - Genéricos, Colecciones y Eventos](guia/06-colecciones-genericos-y-eventos.md "Estructuras tipadas reutilizables, consultas LINQ y patrón Observer")                             | `List<T>`, `Dictionary<K,V>`, [genéricos](# "Clases o métodos parametrizados con &lt;T&gt; reutilizables para distintos tipos") con `where`, `Action`, `event`, [LINQ](# "Consultas integradas en C# para filtrar, ordenar y sumar colecciones")                                                                                                                                      | Inventario genérico, bitácora de combate y logros                      |
|   🔴 7   | [07 - Principios SOLID y Patrones](guia/07-arquitectura-y-patrones-rpg.md "Buenas prácticas de diseño limpio, Strategy y Factory")                                                    | [Principios SOLID](# "5 reglas de arquitectura limpia para mantener el código extensible y desacoplado"), [Strategy](# "Encapsular algoritmos intercambiables detrás de una interfaz, como la IA enemiga"), [Factory](# "Centralizar la creación de objetos complejos en un único punto"), arquitectura desacoplada                                                                         | IA de enemigos, fábrica de monstruos y motor extensible                 |
|   🎨 8   | [08 - Gráficos y Animaciones en Consola](guia/08-graficos-y-animaciones-consola.md "Pixel art monocromo en terminal con bloques Unicode, búfer de caracteres y eventos")              | [Pixel art monocromo](# "Sprites dibujados en blanco y negro usando bloques Unicode como █, ▓, ▒, ░, ▀, ▄"), `SetCursorPosition`, [doble búfer](# "Componer el cuadro completo en un char[] en memoria para animar sin parpadeo"), desacoplamiento UI                                                                                                                              | Sprites de héroes/enemigos y animaciones de duelo por turnos            |
|   💾 9   | [09 - Persistencia con SQLite](guia/09-persistencia-sqlite.md "Normalización, JOIN, GROUP BY, índices, transacciones y consultas parametrizadas en SQLite")                           | [Normalización](# "Diseño en tablas relacionadas con PK y FK evitando listas en texto"), `JOIN`, `GROUP BY`, [índices](# "Estructuras para acelerar búsquedas verificables con EXPLAIN QUERY PLAN"), [consultas parametrizadas](# "Uso de $parametro en SQL para evitar inyección SQL"), [transacciones](# "Confirmar cambios en Partidas e InventarioItems de forma atómica con Commit") | Guardado, análisis estadístico de partidas y mochilas                  |
|  🪟 10  | [10 - Modo Ventana y Lanzador](guia/10-modo-ventana-y-lanzador.md "Cómo construir un lanzador gráfico y modo ventana WinForms reutilizando el dominio y SQLite")                      | `Form`, `[STAThread]`, `ClientSize`, `ShowDialog`, `Timer` (`Tick`), `WinExe`                                                                                                                                                                                                                                                                                         | Lanzador sin consola, `ActualizarVista` y errores típicos en WinForms |
|  🧪 11  | [11 - Testing y Depuración](guia/11-testing-y-depuracion.md "Pruebas unitarias con xUnit (Arrange-Act-Assert, Fact/Theory) y depuración paso a paso con breakpoints")                 | `xUnit`, patrón **AAA**, `[Fact]`, `[Theory]`, `Trait`, breakpoints (`F10`/`F11`)                                                                                                                                                                                                                                                                                | Pruebas automáticas del combate, SQLite y retos `TODO`                |
|  🌐 12  | [12 - Multijugador Local y LAN](guia/12-multijugador-local-y-lan.md "Duelos 1v1 con héroes guardados en el mismo PC o por WiFi usando Sockets TCP/UDP, JSON y async/await")            | `TcpListener`, `TcpClient`, `UdpClient`, `async`/`await`, `HeroeSnapshot`, Host autoritativo                                                                                                                                                                                                                                                                            | Duelo 1v1 Local y por LAN WiFi entre amigos                              |
|  🎵 13  | [13 - Música 8-Bits y Síntesis WAV](guia/13-audio-8bits-y-sintesis-wav.md "Generación matemática de ondas cuadradas y triangulares en formato WAV PCM sin copyright") | Onda cuadrada, onda triangular, cabecera WAV `RIFF` (`44 bytes`), `GCHandle`, audio en memoria | Música chiptune de fondo libre de derechos |
|  🧯 Ref  | [Errores Comunes y Stack Traces](guia/ERRORES_COMUNES_CSHARP.md "Cómo leer stack traces, errores CSxxxx más frecuentes, excepciones comunes y uso correcto de try/catch")             | Compilación (`CSxxxx`) vs ejecución, *stack trace*, `try/catch` vs validación                                                                                                                                                                                                                                                                                              | Diagnóstico rápido cuando falla el código                             |
| 🎮 Extra | [Puente a Unity y Godot (C#)](guia/PUENTE_UNITY_GODOT.md "Cómo trasladar el dominio C#, eventos y bucle del RPG a MonoBehaviour en Unity o Node en Godot")                             | `MonoBehaviour`, `Update`, `Node`, `_Process`, `ScriptableObject`/`Resource`                                                                                                                                                                                                                                                                                            | Llevar la arquitectura del RPG a motores 2D/3D                           |
|  ⚡ Ref  | [Cheat Sheet POO y C#](guia/CHEATSHEET_POO_CSHARP.md "Resumen de 1 página con palabras clave, operadores y comandos dotnet")                                                           | Resumen de palabras clave, acceso, operadores nulos, LINQ y CLI                                                                                                                                                                                                                                                                                                                     | Consulta rápida mientras resuelves los retos                            |
|  🧩 Sol  | [Soluciones de Referencia](ejercicio-final/SOLUCION_REFERENCIA.md "Respuestas modelo para los 6 retos del proyecto final y los mini-retos de los niveles 00–13")                       | Soluciones para los retos `TODO` y los mini-retos de cada nivel                                                                                                                                                                                                                                                                                                                   | Autoevaluación de teoría y práctica                                   |
| 🏆 Final | [Ejercicio Final: Las Crónicas de C#](ejercicio-final/INSTRUCCIONES.md "Guía de los 6 retos TODO para completar el juego RPG por consola y ventana")                                  | Integración total de los módulos + pruebas con `xUnit`                                                                                                                                                                                                                                                                                                                          | RPG completo en consola y ventana para completar                         |

---

## 📁 Estructura del Proyecto

```text
.
├── README.md                                  # Índice general y guía de inicio (v3.7.0)
├── LEEME.txt                                  # Pasos resumidos en texto plano para garantizar el aprendizaje
├── LICENSE                                    # Licencia GNU General Public License v3.0
├── REQUERIMIENTOS.md                          # Requerimientos del SDK y extensiones por editor (VS Code, Antigravity, etc.)
├── GuiaPooRpg.sln                             # Solución .NET (consola + ventana/lanzador + pruebas)
├── Jugar RPG.lnk                              # Acceso directo único en raíz que abre el lanzador sin terminal
├── ejecutables/                               # Scripts lanzadores fuera de la raíz
│   ├── Jugar.vbs                              # Lanzador silencioso con doble clic (recompila si editas .cs)
│   └── Jugar.bat                              # Lanzador alternativo .bat (abre el ejecutable y cierra consola)
├── .gitignore                                 # Ignora bin/, obj/ y bases locales *.db
├── .github/workflows/dotnet.yml               # Integración continua (build + tests base en GitHub Actions)
├── guia/
│   ├── 00-fundamentos-y-sintaxis-csharp.md    # Nivel 0: Tipos de datos, clases públicas/privadas y sintaxis
│   ├── 01-planificacion-y-diagramas-rpg.md    # Nivel 1: Plan general y diagramas de diseño del RPG
│   ├── 02-clases-y-objetos.md                 # Nivel 2: Fundamentos de clases y objetos
│   ├── 03-encapsulamiento.md                  # Nivel 3: Protección de estado y validaciones
│   ├── 04-herencia-y-polimorfismo.md          # Nivel 4: Jerarquías y comportamiento dinámico
│   ├── 05-interfaces-y-composicion.md         # Nivel 5: Contratos y composición flexible
│   ├── 06-colecciones-genericos-y-eventos.md  # Nivel 6: Genéricos, colecciones y eventos
│   ├── 07-arquitectura-y-patrones-rpg.md      # Nivel 7: SOLID y patrones de diseño
│   ├── 08-graficos-y-animaciones-consola.md   # Nivel 8: Pixel art monocromo y animaciones en consola
│   ├── 09-persistencia-sqlite.md              # Nivel 9: Persistencia SQLite, normalización, JOIN y análisis SQL
│   ├── 10-modo-ventana-y-lanzador.md          # Nivel 10: Modo ventana WinForms, diseño seguro, Timer y lanzador gráfico
│   ├── 11-testing-y-depuracion.md             # Nivel 11: Testing unitario con xUnit (AAA, Fact/Theory) y debugging
│   ├── 12-multijugador-local-y-lan.md         # Nivel 12: Duelos 1v1 Local y LAN WiFi (TCP/UDP, JSON, async/await)
│   ├── 13-audio-8bits-y-sintesis-wav.md       # Nivel 13: Música 8-bit procedural y formato WAV en memoria
│   ├── POR_QUE_CSHARP.md                      # Comparativa estadística: ventajas, desventajas y por qué C# en juegos
│   ├── ERRORES_COMUNES_CSHARP.md              # Guía rápida: stack traces, errores CSxxxx y uso correcto de try/catch
│   ├── PUENTE_UNITY_GODOT.md                  # Puente práctico: cómo llevar el dominio del RPG a Unity o Godot C#
│   └── CHEATSHEET_POO_CSHARP.md               # Hoja de consulta rápida de POO y C#
├── tests/
│   └── RpgConsola.Tests/                      # Pruebas unitarias con xUnit (motor base + retos TODO)
│       ├── RpgConsola.Tests.csproj
│       ├── Audio8BitsTests.cs
│       ├── MotorYPersistenciaTests.cs
│       ├── PvpYRedTests.cs
│       ├── RetosEnVivoTests.cs
│       └── RetosPendientesTests.cs
├── ejercicio-final-ventana/                   # Lanzador gráfico y Modo Ventana (WinForms en Windows)
│   ├── RpgVentana.csproj
│   ├── Program.cs                             # Arranque del lanzador, --partida y ruta SQLite compartida
│   ├── FormLanzador.cs                        # Selector: Modo Ventana, Duelo 1v1 PvP, Consola, Tests o Guía
│   ├── FormInicioPartida.cs                   # Continuar/eliminar partida SQLite, crear héroe o ingreso por comando (/crear Paladin)
│   ├── FormConfigurarPvp.cs                   # Configurador 1v1 (Local, Host LAN o Cliente LAN con escaneo WiFi)
│   ├── FormDueloPvp.cs                        # Arena visual 1v1 PvP (barras HP/Maná, animaciones y red)
│   ├── FormJuego.cs                           # Ventana principal con visor pixel art, HP/Energía/Maná/EXP, combate e inventario
│   ├── FormTallerRetos.cs                     # Taller en vivo por personaje (compilación Roslyn en memoria + SQLite)
│   ├── FormVisorGuia.cs                       # Visor Markdown HTML oscuro integrado (README, guías, tooltips y navegación)
│   ├── FormConfiguracionAudio.cs              # Ventana de configuración de audio 8-bit con desplegable (1 a 10)
│   └── FormTienda.cs                          # Tienda gráfica, forja de armaduras y venta (60%)
└── ejercicio-final/
    ├── INSTRUCCIONES.md                       # Retos paso a paso del ejercicio final
    ├── SOLUCION_REFERENCIA.md                 # Soluciones de retos TODO y mini-retos (niveles 00–13)
    ├── RpgConsola.csproj                      # Proyecto de consola .NET 8
    ├── Program.cs                             # Punto de entrada y menú principal
    ├── Interfaces/
    │   ├── ICombate.cs                        # Contrato para entidades que combaten
    │   └── IUsable.cs                         # Contrato para objetos consumibles
    ├── Items/
    │   ├── Item.cs                            # Clase base abstracta de objetos
    │   ├── Arma.cs                            # Armas equipables con bonificador de daño
    │   ├── Armadura.cs                        # Armaduras con reducción % de daño (incluye reto TODO)
    │   └── Pocion.cs                          # Pociones curativas (incluye reto TODO)
    ├── Models/
    │   ├── Personaje.cs                       # Clase base abstracta de personajes
    │   ├── Guerrero.cs                        # Héroe especialista en fuerza, armadura y barra de Energía
    │   ├── Mago.cs                            # Héroe especialista en hechizos (reto TODO)
    │   ├── Arquero.cs                         # Héroe especialista en críticos (reto TODO)
    │   ├── HeroePersonalizado.cs              # Clase extensible creada por comando (ej. Paladín) y guardada en SQLite
    │   ├── Enemigo.cs                         # Enemigos con IA y recompensas
    │   └── Inventario.cs                      # Inventario genérico con restricciones
    ├── Engine/
    │   ├── FabricaEnemigos.cs                 # Patrón Factory para generar enemigos
    │   ├── CreadorHeroePorComando.cs          # Parser /crear para instanciar Paladín o clases por comando (y reflexión)
    │   ├── MotorCombate.cs                    # Bucle de combate por turnos y eventos (reto TODO)
    │   ├── MotorPvp.cs                        # Motor de duelo 1v1 por turnos (Local y Host LAN)
    │   ├── ContextoRetosPersonaje.cs          # Delegados aislados por instancia de héroe
    │   ├── CompiladorRetosRoslyn.cs           # Compilación y validación Roslyn por personaje en memoria
    │   └── ServicioRetosEnVivo.cs             # Catálogo y plantillas TODO de los retos
    ├── Multiplayer/
    │   ├── HeroeSnapshot.cs                   # Clon/DTO serializable del héroe guardado sin tocar SQLite
    │   ├── ProtocoloLanPvp.cs                 # Mensajes y contratos de estado del protocolo LAN
    │   └── RedLanPvp.cs                       # Descubrimiento WiFi UDP y transporte TCP JSON
    ├── bd/
    │   └── rpg_guardado.db                    # Base SQLite compartida (generada automáticamente al jugar)
    ├── Data/
    │   └── RepositorioPartidas.cs             # Persistencia SQLite (partidas, inventario y retos por personaje)
    ├── Audio/
    │   ├── Sintetizador8Bits.cs               # Síntesis procedural de tema chiptune WAV 16-bit libre de derechos
    │   └── ReproductorMusica8Bits.cs          # Reproducción en bucle en memoria con silenciado seguro
    └── UI/
        ├── AnimadorConsola.cs                 # Componente gráfico monocromo y animaciones (PvE y PvP)
        ├── ArenaPvpConsola.cs                 # Menú y duelos 1v1 Local / LAN por consola
        └── TallerRetosConsola.cs              # Taller interactivo por personaje con Roslyn + SQLite
```

---

## 🛠️ Requisitos para Ejecutar el Código

Para compilar y jugar al ejercicio final en tu terminal necesitas el **SDK de .NET 8** (o superior) y las extensiones recomendadas para tu editor.

👉 **Consulta la guía completa de descargas y extensiones por editor (VS Code, Antigravity, Visual Studio, Rider y otros) en [REQUERIMIENTOS.md](REQUERIMIENTOS.md).**

Resumen rápido:

1. Descarga e instala el SDK desde [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) (o en Windows con `winget install Microsoft.DotNet.SDK.8`).
2. Verifica la instalación en tu terminal:
   ```powershell
   dotnet --version
   ```
3. **Abrir el Lanzador (Modo Ventana o Consola):**
   - **Doble clic sin terminal (Windows):** abre `Jugar RPG.lnk` en la raíz (apunta a [ejecutables/Jugar.vbs](ejecutables/Jugar.vbs)) para iniciar la ventana del lanzador al instante sin consola negra. *(Si modificas algún reto `.cs`, `Jugar.vbs` recompila automáticamente en segundo plano).*
   - Desde terminal también puedes ejecutar:
     ```powershell
     dotnet run --project ejercicio-final-ventana
     ```
   - Para abrir directo el **Modo Ventana** sin pasar por el lanzador:
     ```powershell
     dotnet run --project ejercicio-final-ventana -- --ventana
     ```
   - Para abrir directo el **Modo Consola**:
     ```powershell
     cd ejercicio-final
     dotnet run
     ```

   *(Ambos modos comparten la misma base SQLite en `ejercicio-final/bd/rpg_guardado.db`).*
4. O ejecuta las pruebas unitarias desde la raíz para validar tu progreso:
   ```powershell
   dotnet test --filter "Categoria!=RetoTODO"   # Base del motor y SQLite
   dotnet test --filter "Categoria=RetoTODO"    # Tus 6 retos TODO
   ```

> **Consejo:** El proyecto base de `ejercicio-final/` compila y se ejecuta desde el primer momento para que puedas probarlo mientras vas resolviendo los `TODO` uno por uno.

---

## ✍️ Sobre este Proyecto y Autoría

- **Autor:** **Rodrigo Sanzana**
- **Propósito:** Este es únicamente un **proyecto educativo** creado originalmente para ayudar a un amigo que tenía dudas de **Programación Orientada a Objetos (POO)**, y queda abierto para cualquier persona que quiera aprender de forma práctica y entretenida.
- **Origen:** Armado durante la madrugada del **16/12/2026 en Chile**, aprovechando que las colas clasificatorias de TFT estaban cerradas por actualización.
- **Transparencia:** Los diagramas visuales del material (flujo, clases UML, secuencia y arquitectura) fueron elaborados **con ayuda de IA** como apoyo didáctico para facilitar la comprensión.

---

## ⚖️ Licencia

Este proyecto se distribuye bajo la licencia **GNU General Public License v3.0 (GPL-3.0)**. Puedes usar, estudiar, modificar y compartir el contenido libremente siempre que las obras derivadas mantengan la misma licencia. Consulta el texto completo en [LICENSE](LICENSE).
