# 💾 Nivel 9: Persistencia de Datos con SQLite y ADO.NET

> **Objetivo:** Guardar el progreso del jugador en una base de datos real (**SQLite**) aplicando consultas [parametrizadas](# "Consultas SQL con variables como $nombre que impiden ataques de Inyección SQL"), [transacciones](# "Bloque todo-o-nada: si falla al guardar el inventario, se revierte también la tabla Partidas") y un diseño limpio separado en `Data/RepositorioPartidas.cs`.

---

## 1. ¿Por qué Guardar en SQLite y No en Variables?

Todo lo que vive en memoria RAM (`Personaje`, `Inventario`, `salaActual`) desaparece al cerrar la terminal. Con **SQLite** mediante `Microsoft.Data.Sqlite`:
- Guardas partidas en un único archivo local (`rpg_guardado.db`) sin instalar servidores externos.
- Puedes tener múltiples partidas, consultar un resumen rápido (`ListarPartidas`) y eliminar registros con una línea SQL.

---

## 2. Diagrama Entidad-Relación (Tablas en SQLite)

Un personaje puede tener **varios objetos** en su mochila (`1 a N`). Por eso usamos **dos tablas relacionadas** mediante una [clave foránea (*Foreign Key*)](# "Columna PartidaId que vincula cada objeto de InventarioItems con su partida en Partidas"):

```mermaid
erDiagram
    Partidas ||--o{ InventarioItems : "contiene (1 a N)"
    Partidas {
        INTEGER Id PK
        TEXT NombreHeroe
        TEXT ClaseHeroe
        INTEGER Nivel
        INTEGER Experiencia
        INTEGER VidaMaxima
        INTEGER Vida
        INTEGER AtaqueBase
        INTEGER Oro
        INTEGER Mana
        INTEGER ManaMaximo
        INTEGER ArmaduraNatural
        INTEGER SalaActual
        INTEGER EnemigosDerrotados
        TEXT ArmaNombre
        TEXT ArmaduraNombre
        TEXT ActualizadoEn
    }
    InventarioItems {
        INTEGER Id PK
        INTEGER PartidaId FK
        TEXT Tipo
        TEXT Nombre
        TEXT Rareza
        INTEGER Precio
        REAL ValorPrincipal
    }
```

> **Detalle clave (`ON DELETE CASCADE`):** Al borrar una fila en `Partidas`, SQLite borra automáticamente todos sus ítems asociados en `InventarioItems` para no dejar datos huérfanos.

---

## 3. Consultas Parametrizadas: Seguridad Ante Todo

Nunca concatenes entradas del usuario dentro de un string SQL:

```csharp
// ❌ PELIGROSO (Inyección SQL): si el usuario escribe un nombre con comillas, rompe o manipula la consulta
cmd.CommandText = $"INSERT INTO Partidas (NombreHeroe) VALUES ('{heroe.Nombre}')";

// ✅ SEGURO (Consulta parametrizada): SQLite trata $nombre siempre como texto literal
cmd.CommandText = "INSERT INTO Partidas (NombreHeroe) VALUES ($nombre);";
cmd.Parameters.AddWithValue("$nombre", heroe.Nombre);
```
**¿Qué hace?** Separa la estructura de la orden SQL de los datos del usuario; incluso si el héroe se llamara `"'; DROP TABLE Partidas; --"`, SQLite lo guardaría como un nombre normal sin ejecutar ningún comando.

---

## 4. Transacciones (`SqliteTransaction`): Todo o Nada

Al guardar una partida modificamos **dos tablas** (`Partidas` y `InventarioItems`). ¿Qué pasaría si el programa fallara justo después de borrar los ítems viejos y antes de insertar los nuevos? El jugador perdería su mochila.

```csharp
using var conexion = new SqliteConnection(_connectionString);
conexion.Open();

// Inicia una transacción atómica: ningún cambio es definitivo hasta tx.Commit()
using var tx = conexion.BeginTransaction();

// 1. Guardar/actualizar fila principal en Partidas
// 2. DELETE FROM InventarioItems WHERE PartidaId = $pid
// 3. INSERT INTO InventarioItems ... por cada objeto del inventario

tx.Commit(); // Confirma todo junto; si ocurre una excepción antes, se revierte automáticamente
```
**¿Qué hace este bloque?** Garantiza consistencia: o se guardan el héroe y su inventario completo, o la base queda exactamente como estaba antes del guardado.

---

## 5. Hidratar Objetos sin Romper el Encapsulamiento

Recuerda del [Nivel 3](03-encapsulamiento.md "Encapsulamiento y private set") que propiedades como `Nivel`, `Vida` o `Oro` tienen `private set` o `protected set`. Para que [RepositorioPartidas.cs](../ejercicio-final/Data/RepositorioPartidas.cs) pueda reconstruir un héroe guardado sin volver `public set` esas propiedades, usamos métodos [`internal`](# "Visibles dentro del proyecto RpgConsola, ocultos para proyectos externos"):

```csharp
// Dentro de Personaje.cs: accesible desde Data/RepositorioPartidas.cs, protegido para el exterior
internal void RestaurarProgreso(int nivel, int experiencia, int vidaMaxima, int vida, int ataqueBase, int oro)
{
    Nivel = Math.Max(1, nivel);
    Experiencia = Math.Max(0, experiencia);
    VidaMaxima = Math.Max(1, vidaMaxima);
    Vida = Math.Clamp(vida, 1, VidaMaxima);
    AtaqueBase = Math.Max(1, ataqueBase);
    Oro = Math.Max(0, oro);
}
```
**¿Qué hace?** Mantiene las invariantes del juego (por ejemplo `Vida` entre `1` y `VidaMaxima`) incluso al restaurar datos desde disco.

---

## 🧪 Mini-Reto del Nivel 9

Agrega un método de consulta en [RepositorioPartidas.cs](../ejercicio-final/Data/RepositorioPartidas.cs):
1. `IReadOnlyList<ResumenPartida> ListarPorClase(string claseHeroe)` que devuelva solo las partidas de `"Guerrero"`, `"Mago"` o `"Arquero"` usando una consulta parametrizada (`WHERE ClaseHeroe = $clase`).

---

## 📌 Resumen

- **SQLite** ofrece persistencia relacional ligera en un solo archivo `.db`.
- Usa siempre **parámetros (`$valor`)** para evitar inyección SQL y **`SqliteTransaction`** cuando actualices varias tablas juntas.
- Los métodos `internal` permiten restaurar estado desde `Data/` sin exponer `public set` en tus modelos.

---

⬅️ [Nivel 8 — Gráficos y Animaciones en Consola](08-graficos-y-animaciones-consola.md) | ➡️ **Hoja de Consulta:** [Cheat Sheet POO y C#](CHEATSHEET_POO_CSHARP.md)
