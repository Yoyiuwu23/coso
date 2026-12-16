# 💾 Nivel 9: Persistencia de Datos con SQLite y ADO.NET

> **Objetivo:** Guardar el progreso del jugador en una base de datos real (**SQLite**) y aprender a **modelar, consultar y analizar bases de datos relacionales estructuradas** usando [normalización](# "Organizar los datos en tablas sin duplicación ni listas metidas en una sola celda"), `JOIN`, `GROUP BY`, índices, consultas [parametrizadas](# "Consultas SQL con variables como $nombre que impiden ataques de Inyección SQL") y [transacciones](# "Bloque todo-o-nada: si falla al guardar el inventario, se revierte también la tabla Partidas").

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

## 3. Cómo Pensar una Base de Datos Estructurada (Normalización)

En una base de datos relacional cada tabla representa **un tipo de entidad**, cada fila es **un registro único** (identificado por su [Primary Key `PK`](# "Identificador único e irrepetible de cada fila, como Id = 1, 2, 3...")) y cada columna guarda **un solo dato atómico**.

### ¿Por qué NO metimos el inventario dentro de `Partidas`?

Imagina la tentación de añadir una columna `InventarioTexto = "Poción Menor|15, Espada|20"` en `Partidas`:
- ❌ **Viola la [1.ª Forma Normal (1FN)](# "Regla que exige que cada celda contenga un único valor atómico, nunca listas separadas por comas"):** no puedes sumar el valor en oro de las mochilas ni filtrar solo las armaduras con SQL.
- ❌ **Viola la integridad:** si borras un objeto o cambias un campo, tienes que manipular texto manualmente.
- ✅ **Diseño normalizado (`Partidas` + `InventarioItems`):** cada objeto es una fila propia con tipo (`TEXT`), `Precio` (`INTEGER`) y `PartidaId` (`FK`) apuntando al dueño. Así puedes consultar, filtrar, contar y sumar con precisión.

### Regla práctica para analizar cualquier esquema relacional

1. **Identifica la cardinalidad:**
   - **1 a 1 (`1:1`):** Datos únicos de esa entidad (por ejemplo, `ArmaEquipada` dentro de `Partidas`).
   - **1 a Muchos (`1:N`):** Un dueño con varios hijos (`Partidas` → `InventarioItems`). La **Clave Foránea (`FK`)** siempre va en la tabla del lado **"Muchos"**.
   - **Muchos a Muchos (`N:M`):** Requiere una tabla intermedia (por ejemplo, si varios héroes compartieran un catálogo de logros: `PartidaLogros(PartidaId, LogroId)`).
2. **Elige restricciones estrictas (`NOT NULL`, `CHECK`, `FOREIGN KEY`):** impiden que entren datos corruptos incluso fuera de tu código C#.

---

## 4. Consultas SQL para Analizar tus Datos

Una gran ventaja de guardar en SQLite en lugar de un archivo plano es poder **analizar** el estado del juego con consultas SQL declarativas:

### A. Unir tablas con `INNER JOIN` y `LEFT JOIN`

```sql
-- INNER JOIN: muestra cada héroe junto con cada objeto que lleva en su mochila
-- (si un héroe tiene la mochila vacía, NO aparecerá en el resultado)
SELECT p.NombreHeroe, p.ClaseHeroe, i.Tipo, i.Nombre AS Objeto, i.Precio
FROM Partidas p
INNER JOIN InventarioItems i ON i.PartidaId = p.Id
ORDER BY p.NombreHeroe, i.Precio DESC;

-- LEFT JOIN: muestra TODOS los héroes, incluso los que tienen 0 objetos (saldrán con NULL en Objeto)
SELECT p.NombreHeroe, i.Nombre AS Objeto
FROM Partidas p
LEFT JOIN InventarioItems i ON i.PartidaId = p.Id;
```
**¿Qué hace?** `ON i.PartidaId = p.Id` empareja cada objeto con su dueño. Usa **`INNER JOIN`** cuando solo te interesen coincidencias reales y **`LEFT JOIN`** cuando no quieras perder filas de la tabla principal aunque no tengan hijos.

---

### B. Resúmenes y estadísticas con `GROUP BY`, `HAVING` y funciones agregadas

```sql
-- 1. Estadísticas por clase de héroe: total de partidas, nivel promedio y récord de victorias
SELECT
    ClaseHeroe,
    COUNT(*)                  AS TotalPartidas,
    ROUND(AVG(Nivel), 2)      AS NivelPromedio,
    MAX(EnemigosDerrotados)   AS RecordVictorias
FROM Partidas
GROUP BY ClaseHeroe
ORDER BY RecordVictorias DESC;

-- 2. Valor total en oro de la mochila de cada héroe (equivalente SQL al Reto 4B)
SELECT
    p.Id,
    p.NombreHeroe,
    COUNT(i.Id)              AS CantidadObjetos,
    COALESCE(SUM(i.Precio), 0) AS ValorMochilaOro
FROM Partidas p
LEFT JOIN InventarioItems i ON i.PartidaId = p.Id
GROUP BY p.Id, p.NombreHeroe
HAVING ValorMochilaOro >= 30;
```
**¿Qué hace?**
- `GROUP BY` agrupa muchas filas en un solo resumen por clase o por héroe.
- `COUNT`, `AVG`, `MAX`, `SUM` calculan métricas sobre cada grupo (`COALESCE(..., 0)` convierte `NULL` en `0` si la mochila está vacía).
- **`WHERE` vs `HAVING`:** `WHERE` filtra filas individuales *antes* de agrupar; `HAVING` filtra grupos *después* de calcular `SUM`/`COUNT`.

---

## 5. Índices y Análisis de Rendimiento (`EXPLAIN QUERY PLAN`)

Cuando una tabla crece a miles o millones de filas, buscar `WHERE PartidaId = 5` obligaría a SQLite a leer toda la tabla de punta a punta ([*Full Table Scan*](# "Recorrer todas las filas una por una por falta de un índice")).

Un **[índice](# "Estructura ordenada aparte que permite saltar directo a las filas buscadas sin escanear toda la tabla")** funciona como el índice alfabético de un libro:

```sql
-- Crea un índice sobre la clave foránea para acelerar búsquedas y JOINs de inventario
CREATE INDEX IF NOT EXISTS idx_inventario_partida
ON InventarioItems (PartidaId);

-- Verifica cómo SQLite planea ejecutar tu consulta SIN adivinar:
EXPLAIN QUERY PLAN
SELECT * FROM InventarioItems WHERE PartidaId = 1;
```
**¿Qué te muestra `EXPLAIN QUERY PLAN`?**
- Sin índice: `SCAN InventarioItems` *(lento en tablas grandes: revisa todas las filas)*.
- Con índice: `SEARCH InventarioItems USING INDEX idx_inventario_partida (PartidaId=?)` *(rápido: salta directo a los ítems de esa partida)*.

> **Regla de oro:** Crea índices en las **claves foráneas (`FK`)** y en columnas que uses muy seguido dentro de `WHERE` o `ORDER BY`, pero no abuses en columnas que casi nunca consultas porque cada `INSERT`/`UPDATE` debe actualizar los índices.

---

## 6. Consultas Parametrizadas: Seguridad Ante Todo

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

## 7. Transacciones (`SqliteTransaction`): Todo o Nada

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

## 8. Hidratar Objetos sin Romper el Encapsulamiento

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

1. Agrega un método en [RepositorioPartidas.cs](../ejercicio-final/Data/RepositorioPartidas.cs): `IReadOnlyList<ResumenPartida> ListarPorClase(string claseHeroe)` que devuelva solo las partidas de `"Guerrero"`, `"Mago"` o `"Arquero"` usando una consulta parametrizada (`WHERE ClaseHeroe = $clase`).
2. *(Reto SQL extra)* Escribe una consulta con `LEFT JOIN` y `GROUP BY` que liste cada `NombreHeroe` junto con la cantidad de objetos de rareza `'Epico'` que posee.

---

## 📌 Resumen

- Una base relacional bien estructurada separa entidades en tablas normalizadas (`1:N` con `PK` y `FK`), evitando listas metidas en un solo campo de texto.
- `INNER JOIN` / `LEFT JOIN` combinan tablas relacionadas; `GROUP BY` + `HAVING` + `SUM`/`COUNT`/`AVG` permiten analizar los datos sin cargar todo en C#.
- Los **índices** sobre claves foráneas aceleran búsquedas y puedes verificarlo con `EXPLAIN QUERY PLAN`.
- Usa siempre **parámetros (`$valor`)** para evitar inyección SQL y **`SqliteTransaction`** cuando actualices varias tablas juntas.
- Los métodos `internal` permiten restaurar estado desde `Data/` sin exponer `public set` en tus modelos.

---

⬅️ [Nivel 8 — Gráficos y Animaciones en Consola](08-graficos-y-animaciones-consola.md) | ➡️ **Hoja de Consulta:** [Cheat Sheet POO y C#](CHEATSHEET_POO_CSHARP.md)
