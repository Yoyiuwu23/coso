# 📊 ¿Por Qué C# y No Otro Lenguaje? (Estadísticas, Ventajas y Desventajas)

> **Tesis directa:** C# **no es técnicamente perfecto** en todos los frentes, pero ocupa el punto medio más rentable entre **velocidad de desarrollo, arquitectura POO limpia, rendimiento real y salida laboral**. Para bien o para mal, es uno de los grandes estándares de la industria de videojuegos (especialmente en indie, móvil y AA) y de la ingeniería de software general.

---

## 1. El Panorama en Números (Mercado 2024–2025)

Para entender por qué aprender POO con C# tiene sentido práctico, hay que mirar **dos métricas distintas** que suelen confundirse: **cuántos juegos se publican** frente a **dónde se concentra el dinero AAA**.

### Cuota de Motores en Steam (2024–2025)

*Fuente: análisis de mercado basados en datos de Steam (Sensor Tower / Video Game Insights, 2024–2025).*

| Motor / Lenguaje principal | % de juegos lanzados en Steam | % de ingresos totales en Steam | Perfil dominante |
| :--- | :---: | :---: | :--- |
| **Unity (C#)** | **~51%** | **~26%** | Indie, móvil, AA, prototipos comerciales |
| **Unreal Engine (C++ / Blueprints)** | **~28%** | **~31%** | AA, AAA, 3D fotorrealista |
| **Motores propios (principalmente C++)** | **~13%** | **~41%** | Superproducciones AAA y franquicias históricas |
| **Godot (GDScript ~78% / C# ~16%)** | **~5%** | **<1–2%** | Indie abierto, 2D/3D ligero, *game jams* |
| **GameMaker / Otros** | **~4%** | **<2%** | Indie 2D clásico y nichos |

```text
JUEGOS LANZADOS EN STEAM (VOLUMEN)       INGRESOS TOTALES EN STEAM (DINERO AAA)
Unity (C#)     ██████████ ~51%           Motores AAA (C++) ████████ ~41%
Unreal (C++)   ██████     ~28%           Unreal (C++)      ██████   ~31%
Propios (C++)  ███        ~13%           Unity (C#)        █████    ~26%
Godot          █          ~5%            Otros / Godot     ▏        <2%
```

**Qué dice realmente esta estadística (sin fanatismo):**
* **Si miras volumen de proyectos y empleo indie/móvil:** C# (vía Unity, además de su presencia en Godot y MonoGame) impulsa **más de la mitad de los lanzamientos en Steam** y lidera eventos como la **Global Game Jam 2025 (~64% de envíos en Unity)** y el desarrollo móvil multiplataforma.
* **Si miras superproducciones AAA de altísimo presupuesto:** **C++ manda** con diferencia (~72% de los ingresos si sumas motores propios AAA + Unreal Engine).

### Adopción como Lenguaje (Más Allá de un Solo Motor)

* **Industria global (*Stack Overflow Developer Survey 2024–2025*):** C# es utilizado por aproximadamente el **27%–29% de los desarrolladores profesionales** (puesto 7.º–8.º global, por delante de **C++**, **PHP** y **Ruby**), con **.NET** figurando entre los ecosistemas más usados fuera del navegador.
* **Dentro de Godot (*Godot Community Poll*, +9,600 encuestados):** aunque **[GDScript](# "Lenguaje propio de Godot de sintaxis parecida a Python, muy rápido para prototipar dentro del editor")** domina con un **~77%–80%** por su integración inmediata, **~16% elige C# (.NET)** (frente a **<3%** en C++ vía GDExtension). Incluso donde C# es opcional, ~1 de cada 6 desarrolladores lo prefiere por tipado estático, rendimiento CPU y reutilización de librerías `.NET`.

---

## 2. Comparativa Técnica Frente a Otros Lenguajes de Juegos

| Lenguaje | Motores / Uso típico | Memoria | Rendimiento CPU | Velocidad al programar | Curva para POO sólida | Riesgo principal en juegos |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- |
| **C#** | Unity, Godot (.NET), MonoGame, herramientas | [GC](# "Garbage Collector: libera memoria automáticamente, pero puede causar micro-tirones si creas basura por frame") + `struct` | Muy alto | Alta | **Excelente** (interfaces, genéricos, eventos) | Micro-pausas del GC si asignas memoria en `Update()` |
| **C++** | Unreal Engine, motores propios AAA, consolas | Manual / *smart pointers* | **Máximo** | Baja–Media | Compleja (punteros, headers, UB) | Compilación lenta y errores críticos de memoria |
| **GDScript** | Godot (nativo) | Conteo de referencias | Medio–Bajo (interpretado) | **Muy alta** | Básica (tipado opcional) | Menor rendimiento bruto y nulo uso fuera de Godot |
| **Lua / Luau** | Roblox, LÖVE2D, scripting en motores C++ | GC ligero | Medio (muy rápido con LuaJIT) | **Muy alta** | Basada en tablas (no POO clásica) | Sin tipado estático nativo (más fallos en escala grande) |
| **JS / TypeScript** | Phaser, Three.js, juegos web / móviles | GC | Medio | Alta | Buena (con TypeScript) | Limitado por el navegador / WebView para 3D pesado |
| **Java / Kotlin** | LibGDX, Minecraft (Java Edition), Android | GC | Alto | Media–Alta | Muy buena | Menor adopción actual en motores 3D comerciales |
| **Rust** | Bevy, motores experimentales | *Ownership* en compilación | **Máximo** | Media–Baja | Usa *traits* y ECS (sin herencia clásica) | Curva alta y ecosistema de motores aún joven |

---

## 3. Ventajas Reales de C# (Por Qué Se Volvió Estándar)

1. **El equilibrio justo entre C++ y Python/GDScript:** escribe código limpio y legible sin pelearte con punteros ni archivos `.h`/`.cpp`, pero mantiene rendimiento compilado ([JIT](# "Just-In-Time: compila código intermedio a código máquina optimizado al ejecutar") / [AOT](# "Ahead-Of-Time: compila directamente a binario nativo antes de distribuir")) muy superior a lenguajes puramente interpretados.
2. **Tipado estático que protege proyectos medianos y grandes:** en un RPG con 50 tipos de objetos, estados y misiones, que el compilador detecte errores de tipo antes de pulsar *Play* ahorra horas de depuración que en Lua o GDScript sin tipado estallan recién en partida.
3. **POO moderna y transferible de verdad:** aprender `abstract`, `interface`, `virtual`/`override`, genéricos (`List<T>`), [LINQ](# "Consultas integradas en el lenguaje para filtrar, ordenar y transformar colecciones") y `event Action` en C# te sirve exactamente igual en **Unity**, **Godot C#**, **MonoGame** y software empresarial.
4. **Herramientas profesionales de primer nivel:** Visual Studio, VS Code y JetBrains Rider ofrecen autocompletado preciso, refactorización segura de nombres/clases en todo el proyecto y depuración paso a paso sin fricción.
5. **Plan B laboral inmediato (el argumento más pragmático):** si aprendes GDScript o GML y decides no dedicarte a videojuegos, empiezas casi de cero fuera del motor. Con C# y .NET tienes acceso directo al **~27%–29% del mercado profesional** (APIs web, backend cloud, desktop, automatización y datos).

---

## 4. Desventajas Reales de C# (Sin Maquillaje)

> [!WARNING]
> Elegir un lenguaje estándar no significa ignorar sus costos. Estas son las fricciones reales que encontrarás si llevas C# al límite en videojuegos:

1. **El *Garbage Collector* (GC) exige disciplina en tiempo real:** aunque no gestionas memoria manualmente, crear listas, strings o clases (`new`) dentro del bucle de 60–144 FPS acumula basura que el recolector debe limpiar, provocando micro-tirones (*stuttering*). En juegos exigentes terminas usando `struct`, `Span<T>` o *Object Pooling* para evitarlo.
2. **No domina el AAA fotorrealista de gama alta:** los estudios AAA masivos siguen apostando por **C++** (Unreal o motores internos) porque necesitan control total sobre memoria, caché de CPU, SIMD y SDKs propietarios de consolas sin capa gestionada encima.
3. **Dependencia histórica del ecosistema Unity ("riesgo de plataforma"):** buena parte de la hegemonía de C# en juegos existe gracias a Unity. La polémica de precios de Unity en 2023 recordó a toda la industria que depender de un único motor propietario conlleva riesgo comercial, impulsando migraciones hacia Godot o motores propios.
4. **Más ceremonia inicial que GDScript o Lua:** montar `.csproj`, SDK `.NET` y compilación tiene más fricción inicial que abrir un script suelto y mover un sprite en 5 minutos (como ocurre en LÖVE2D, GameMaker o Godot con GDScript).
5. **Peso del runtime y exportaciones:** aunque .NET moderno soporta NativeAOT, empaquetar aplicaciones C# tradicionales suele generar binarios más pesados que un ejecutable minimalista en C, C++ o Rust.

---

## 5. Guía Rápida de Decisión: ¿Qué Lenguaje Elegir Según Tu Meta?

| Si tu objetivo principal es... | Mejor elección | Por qué |
| :--- | :--- | :--- |
| Aprender POO sólida aplicable a juegos **y** a trabajo general | **C#** | Estándar industrial en ambos mundos, tipado fuerte y sintaxis limpia |
| Lanzar juegos indie 2D/3D multiplataforma o móvil con gran comunidad | **C# (Unity)** o **C# / GDScript (Godot)** | Máxima cantidad de tutoriales, assets y casos comerciales reales |
| Trabajar en estudios AAA de gráficos 3D pesados o motores propios | **C++** | Es el lenguaje rey en Unreal Engine y motores AAA in-house |
| Prototipar rápido en *game jams* 2D con mínima fricción | **GDScript (Godot)** o **Lua (LÖVE2D)** | Iteración instantánea sin boilerplate de compilación |
| Hacer juegos directos en navegador sin descargas | **TypeScript** (Phaser / Three.js) | Corre nativamente en cualquier navegador con tipado seguro |

---

## 📌 Veredicto: "Para Bien o Para Mal, el Estándar"

C# no es el más rápido al nivel del hardware (ese trono es de **C++** y **Rust**) ni el más minimalista para un prototipo de fin de semana (ahí ganan **GDScript** y **Lua**). Su fuerza está en ser **lo suficientemente rápido para casi cualquier juego comercial, lo suficientemente limpio para mantener arquitecturas grandes sin volverse loco, y lo suficientemente estándar para abrirte puertas tanto en videojuegos como fuera de ellos**.

---

## 📚 Fuentes de Referencia de los Datos Citados

* **Cuota de motores en Steam (2024–2025):** análisis de lanzamientos e ingresos por motor basados en datos de Steam reportados por Sensor Tower / Video Game Insights (~51% lanzamientos Unity, ~28% Unreal, ~13% motores propios; ingresos ~41% propios, ~31% Unreal, ~26% Unity).
* **Global Game Jam 2025 y desarrollo móvil:** reportes de participación por motor (~64% en Unity) y métricas públicas de enfoque multiplataforma/móvil de Unity.
* **Uso de lenguajes en Godot:** *Godot Community Poll* (+9,600 desarrolladores: ~77%–80% GDScript, ~16% C#, <3% C++).
* **Adopción global de C#:** *Stack Overflow Developer Survey (2024–2025)* (~27%–29% de uso entre desarrolladores profesionales).

---

⬅️ [Volver al Índice General](../README.md) | ➡️ **Comenzar el curso:** [Nivel 0 — Fundamentos y Sintaxis de C#](00-fundamentos-y-sintaxis-csharp.md)
