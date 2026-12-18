# 🌐 Nivel 12: Multijugador 1v1 Local y LAN (Mismo WiFi)

> **Objetivo:** Implementar combates **1v1 entre dos héroes guardados** tanto en el mismo PC (Local por turnos) como entre dos equipos en la misma red WiFi (LAN), usando `System.Net.Sockets`, serialización JSON, `async`/`await` y una arquitectura [Host Autoritativo](# "Solo el anfitrión calcula el daño y decide quién gana; el cliente envía acciones y dibuja el estado recibido").

---

## 1. Clonar Sin Dañar la Campaña (`HeroeSnapshot`)

Cuando dos amigos pelean 1v1 con sus personajes subidos de nivel, hay dos reglas clave:
1. **Entran al duelo al 100% de HP y Maná** (manteniendo su `Nivel`, `AtaqueBase`, arma, armadura y pociones guardadas en SQLite).
2. **Cuando uno pierde, simplemente se acaba el duelo:** no se borra ni se corrompe su partida de aventura en `rpg_guardado.db`.

En [`HeroeSnapshot.cs`](../ejercicio-final/Multiplayer/HeroeSnapshot.cs) convertimos cualquier `Personaje` en un [DTO](# "Data Transfer Object: objeto liviano solo con datos, ideal para clonar o enviar por red como JSON") inmutable (`record`):

```csharp
HeroeSnapshot snapshot = HeroeSnapshot.DesdePersonaje(partidaCargada.Heroe);
Personaje combatiente = snapshot.ReconstruirParaDuelo();
```

Además de proteger la partida SQLite en local, `HeroeSnapshot` es exactamente lo que viaja en JSON por la red cuando el Cliente se conecta a una sala LAN.

---

## 2. Un Mismo Motor Para Local, LAN y WinForms (`MotorPvp`)

En [`MotorPvp.cs`](../ejercicio-final/Engine/MotorPvp.cs), la lógica de cada turno vive en un único método `EjecutarTurno(atacante, defensor, opcion)`:

* **`"1"` / `"2"`:** ataca o usa habilidad especial (`ICombate`), y si `!defensor.EstaVivo`, declara ganador al instante.
* **`"3"`:** consume la primera poción del inventario.
* **`"4"`:** rendición táctica; el rival gana de inmediato y el duelo termina.

Así, **Consola Local**, **WinForms Local** y el **Host LAN** ejecutan exactamente la misma regla sin duplicar fórmulas de daño.

---

## 3. Cómo Funciona el Multijugador LAN en el Mismo WiFi

```text
[HOST - Jugador 1]                              [CLIENTE - Jugador 2]
  │                                                │
  ├─ 1. Emite anuncio UDP broadcast (:5056) ─────▶ │  Escanea salas en WiFi (2.5–3 s)
  │                                                │
  │  ◀── 2. Conecta por TCP (:5055) + "HOLA" ──────┤  Envía su HeroeSnapshot en JSON
  │                                                │
  ├─ 3. Envía "INICIO" con EstadoDueloLan ────────▶│  Dibuja ambos héroes y espera turno
  │                                                │
  │  (Turno J1) Ejecuta turno en MotorPvp          │
  ├─ 4. Envía "ESTADO" actualizado ───────────────▶│  Ahora IndiceJugadorActivo == 2
  │                                                │
  │  ◀── 5. Envía "ACCION" ("1".."4") ─────────────┤  Cliente pulsa Atacar/Habilidad
  │                                                │
  ├─ 6. Host valida y aplica daño; si HP == 0      │
  └──── envia "FIN" con IndiceGanador ────────────▶│  Ambos muestran 🏆 Victoria y cierran
```

### ¿Por qué TCP para la partida y UDP para descubrir la sala?

* **[UDP Broadcast](# "Envía paquetes cortos a toda la red local sin conexión previa; ideal para anunciar salas en el WiFi") (`UdpClient`, puerto `5056`):** sirve para que tu amigo encuentre tu sala en una lista sin tener que preguntarte tu IP. Si el router WiFi bloquea *broadcast*, siempre queda el ingreso manual de IP como respaldo (`DescubrimientoLan.ObtenerIpLocalIpv4()`).
* **[TCP](# "Protocolo fiable que garantiza entrega en orden sin perder jugadas ni corromper mensajes") (`TcpListener` / `TcpClient`, puerto `5055`):** en un RPG por turnos no puedes perder una jugada ni recibir el turno 3 antes que el 2. Usamos mensajes JSON de una sola línea (`StreamWriter.WriteLineAsync` / `StreamReader.ReadLineAsync`).

---

## 4. `async` / `await` en WinForms y Firewall en Windows

* **No bloquees la ventana mientras esperas al rival:** igual que con `Timer` en animaciones, en [`FormConfigurarPvp.cs`](../ejercicio-final-ventana/FormConfigurarPvp.cs) y [`FormDueloPvp.cs`](../ejercicio-final-ventana/FormDueloPvp.cs) todas las esperas de red usan `await` (`AcceptTcpClientAsync`, `RecibirAsync`). Así la interfaz sigue respondiendo y el botón **Cancelar** funciona al instante.
* **Desactiva botones durante envío/espera:** en modo LAN, los 4 botones de combate solo están habilitados cuando `IndiceJugadorActivo` coincide con tu rol (`1` Host, `2` Cliente) y mientras no haya acabado el duelo.
* **Primer uso en Windows Firewall:** la primera vez que abras una sala LAN como Host, Windows preguntará si permites acceso a la red **Privada** (tu WiFi de casa). Si la red está configurada como *Pública*, el Firewall puede bloquear al Cliente hasta autorizarlo.

---

## 5. Cómo Probar el LAN Sin Necesitar Dos Computadores

Puedes probar todo el flujo LAN en **tu mismo PC** usando dos ventanas:
1. Abre dos instancias desde `Jugar RPG.lnk` o [ejecutables/Jugar.vbs](../ejecutables/Jugar.vbs) (o una en consola y otra en ventana, usando dos héroes guardados distintos).
2. En la primera elige **LAN — Crear Sala (Host)**.
3. En la segunda elige **LAN — Unirse a Sala (Cliente)**: aparecerá tu sala local o escribe `127.0.0.1` en IP del Host y pulsa conectar.

---

## 🧪 Mini-Reto del Nivel 12

Abre [`ejercicio-final/Multiplayer/HeroeSnapshot.cs`](../ejercicio-final/Multiplayer/HeroeSnapshot.cs) y [`ejercicio-final/Engine/MotorPvp.cs`](../ejercicio-final/Engine/MotorPvp.cs): agrega un contador en `EstadoDueloLan` o en la bitácora del duelo para mostrar **cuántos turnos duró el combate** y **qué porcentaje de vida le quedó al ganador** al finalizar el 1v1, y escribe un test en [`PvpYRedTests.cs`](../tests/RpgConsola.Tests/PvpYRedTests.cs) que valide ese cálculo.

---

## 📌 Resumen

* `HeroeSnapshot` separa el héroe guardado en SQLite de su clon de combate 1v1 y permite enviarlo en JSON por red.
* **Host autoritativo** significa que solo el anfitrión calcula daño, críticos y ganador, evitando trampas o desincronizaciones.
* **UDP** descubre salas automáticamente en el WiFi (`5056`) y **TCP** transmite turnos ordenados y fiables (`5055`) usando `async`/`await` sin congelar WinForms.

---

⬅️ [Nivel 11 — Testing y Depuración](11-testing-y-depuracion.md) | ➡️ **Siguiente:** [Nivel 13 — Música 8-Bits y Síntesis WAV](13-audio-8bits-y-sintesis-wav.md)
