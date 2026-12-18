# 🎵 Nivel 13: Música 8-Bits y Síntesis WAV Sin Copyright

> **Objetivo:** Generar música de fondo estilo consola retro **100% original y libre de derechos** directamente en C# mediante síntesis matemática de ondas ([onda cuadrada](# "Forma de onda que alterna entre +1 y -1, característica del canal principal de NES y Game Boy") y [onda triangular](# "Forma de onda suave que sube y baja en línea recta, usada para bajos en consolas 8-bit")) y empaquetarla en un archivo **WAV PCM en memoria** sin depender de MP3 ni librerías externas.

---

## 1. ¿Por Qué Generar el Audio por Código y No Bajar un MP3?

* **Cero problemas de copyright:** tú compones nota por nota usando frecuencias en Hertz (`Hz`).
* **Cero archivos pesados ni librerías extra:** toda la canción pesa unos pocos bytes de código C# (`Sintetizador8Bits.cs`) y se genera en memoria al arrancar el juego.
* **Control total:** puedes cambiar el volumen, el ritmo o crear una fanfarria distinta modificando un arreglo de `NotaMusical`.

---

## 2. Cómo Se Dibuja una Onda de 8 Bits en C#

El sonido digital es una secuencia de números (`short`, de `-32768` a `+32767`) medidos **22,050 veces por segundo** ([frecuencia de muestreo](# "Cantidad de muestras de audio por segundo; 22050 Hz ofrece sonido claro para chiptunes con la mitad de memoria que 44100 Hz")).

```text
Onda Cuadrada (Melodía)          Onda Triangular (Bajo suave)
 +1 ──┐   ┌───┐   ┌───            +1     /\      /\
      │   │   │   │                     /  \    /  \
 -1   └───┘   └───┘               -1   /    \  /    \
```

En [`Sintetizador8Bits.cs`](../ejercicio-final/Audio/Sintetizador8Bits.cs), cada muestra se calcula con el tiempo `t = i / 22050.0`:

```csharp
double ondaPrincipal = nota.FrecuenciaHz > 0
    ? (Math.Sin(2.0 * Math.PI * nota.FrecuenciaHz * t) >= 0 ? 1.0 : -1.0)
    : 0.0;

double ondaBajo = freqBajo > 0
    ? 4.0 * Math.Abs(((t * freqBajo) % 1.0) - 0.5) - 1.0
    : 0.0;
```

> [!TIP]
> **¿Por qué ves una pequeña variable `env` (envolvente) al inicio y final de cada nota?** Si cortas de golpe una onda cuadrada a mitad de ciclo, el altavoz produce un *"click"* molesto. Multiplicar los primeros y últimos ~12 ms por una rampa `0 → 1` elimina el chasquido manteniendo el carácter retro.

---

## 3. Estructura de un Archivo WAV en Memoria (`44 bytes`)

Para que Windows reconozca tus muestras `short[]` como audio estándar sin comprimir ([PCM](# "Pulse Code Modulation: formato de audio digital sin compresión fácil de construir con BinaryWriter")), basta anteponer una cabecera estándar de **44 bytes** con `BinaryWriter`:

| Posición | Campo | Valor en este proyecto | Qué indica |
| :---: | :--- | :--- | :--- |
| `0..11` | `RIFF` + tamaño + `WAVE` | `"RIFF"`, `36 + datos`, `"WAVE"` | Identifica el contenedor WAV |
| `12..35` | `fmt ` + formato PCM | `1` (PCM), `1` canal, `22050` Hz, `16` bits | Calidad y tipo de muestra |
| `36..43` | `data` + tamaño | `"data"`, `muestras * 2` bytes | Inicio del audio real |

---

## 4. Reproducción en Segundo Plano (`ReproductorMusica8Bits`)

En [`ReproductorMusica8Bits.cs`](../ejercicio-final/Audio/ReproductorMusica8Bits.cs) reproducimos ese `byte[]` en bucle asíncrono usando `winmm.dll` (`PlaySound` con `SND_MEMORY | SND_ASYNC | SND_LOOP`) solo cuando `OperatingSystem.IsWindows()` es verdadero:

1. **Fijar el buffer con `GCHandle`:** como el audio sigue sonando mientras el recolector de basura ([GC](# "Garbage Collector de .NET: puede mover arreglos en memoria si no están fijados con GCHandleType.Pinned")) trabaja, fijamos el `byte[]` en memoria mientras dure la música.
2. **Control de volumen continuo (1 a 10) sin reiniciar:** `EstablecerVolumen(int nivel)` llama a `waveOutSetVolume` de Windows, escalando la ganancia en vivo (`1` a `10`) mediante el desplegable de `FormConfiguracionAudio` **sin detener ni reiniciar la canción desde el principio**.
3. **Silenciar y liberar en `Dispose()`:** al desactivar el check **🔊 Música de fondo activada** o cerrar el juego, se detiene el bucle, se restablece el volumen de sesión y se libera el `GCHandle`.

---

## 🧪 Mini-Reto del Nivel 13

Abre [`ejercicio-final/Audio/Sintetizador8Bits.cs`](../ejercicio-final/Audio/Sintetizador8Bits.cs) y crea un método estático `GenerarFanfarriaVictoriaWav()` reutilizando `SintetizadorNotasAWav(...)` con una secuencia corta de 4 notas ascendentes (`C5 = 523.25`, `E5 = 659.25`, `G5 = 783.99`, `C6 = 1046.50`), y añade un test en [`Audio8BitsTests.cs`](../tests/RpgConsola.Tests/Audio8BitsTests.cs) que verifique su cabecera `RIFF`/`WAVE`.

---

## 📌 Resumen

* Con `Math.Sin` (onda cuadrada) y una función lineal (onda triangular) creas audio retro 100% libre de copyright en menos de 100 líneas.
* Una cabecera `RIFF/WAVE` de **44 bytes** convierte cualquier lista de `short` en un WAV reproducible sin librerías externas.
* Mantener `Sintetizador8Bits` puro en `net8.0` permite validarlo con `xUnit` en cualquier sistema operativo, aislando la llamada Windows en `ReproductorMusica8Bits`.

---

⬅️ [Nivel 12 — Multijugador Local y LAN](12-multijugador-local-y-lan.md) | ➡️ **Guía Práctica:** [Errores Comunes y Stack Traces](ERRORES_COMUNES_CSHARP.md)
