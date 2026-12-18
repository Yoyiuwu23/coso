using Microsoft.Data.Sqlite;
using RpgConsola.Engine;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Data;

public sealed record RetoGuardadoPersonaje(
    string RetoId,
    string CodigoCSharp,
    bool Completado,
    string ActualizadoEn
);

public record ResumenPartida(
    long Id,
    string NombreHeroe,
    string ClaseHeroe,
    int Nivel,
    int SalaActual,
    int EnemigosDerrotados,
    string ActualizadoEn
);

public record PartidaCargada(
    long Id,
    Personaje Heroe,
    int SalaActual,
    int EnemigosDerrotados
);

/// <summary>
/// Capa de persistencia con SQLite para guardar y reanudar partidas del RPG.
/// </summary>
public class RepositorioPartidas
{
    private readonly string _connectionString;

    public string RutaArchivoDb { get; }

    public RepositorioPartidas(string? rutaArchivoDb = null)
    {
        RutaArchivoDb = rutaArchivoDb ?? ObtenerRutaDbPorDefecto();
        string? carpeta = Path.GetDirectoryName(Path.GetFullPath(RutaArchivoDb));
        if (!string.IsNullOrWhiteSpace(carpeta))
            Directory.CreateDirectory(carpeta);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = RutaArchivoDb,
            ForeignKeys = true
        }.ToString();

        InicializarEsquema();
    }

    public static string ObtenerRutaDbPorDefecto()
    {
        string? raiz = ServicioRetosEnVivo.EncontrarRaizSolucion();
        return raiz is not null
            ? Path.Combine(raiz, "ejercicio-final", "bd", "rpg_guardado.db")
            : Path.Combine(AppContext.BaseDirectory, "bd", "rpg_guardado.db");
    }

    private SqliteConnection AbrirConexion()
    {
        var conexion = new SqliteConnection(_connectionString);
        conexion.Open();
        return conexion;
    }

    private void InicializarEsquema()
    {
        using var conexion = AbrirConexion();
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Partidas (
                Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                NombreHeroe         TEXT    NOT NULL,
                ClaseHeroe          TEXT    NOT NULL,
                Nivel               INTEGER NOT NULL,
                Experiencia         INTEGER NOT NULL,
                VidaMaxima          INTEGER NOT NULL,
                Vida                INTEGER NOT NULL,
                AtaqueBase          INTEGER NOT NULL,
                Oro                 INTEGER NOT NULL,
                Mana                INTEGER NOT NULL,
                ManaMaximo          INTEGER NOT NULL,
                Energia             INTEGER NOT NULL DEFAULT 50,
                EnergiaMaximo       INTEGER NOT NULL DEFAULT 50,
                ArmaduraNatural     INTEGER NOT NULL,
                SalaActual          INTEGER NOT NULL,
                EnemigosDerrotados  INTEGER NOT NULL,
                ArmaNombre          TEXT    NULL,
                ArmaDanio           INTEGER NULL,
                ArmaRareza          TEXT    NULL,
                ArmaPrecio          INTEGER NULL,
                ArmaduraNombre      TEXT    NULL,
                ArmaduraReduccion   REAL    NULL,
                ArmaduraRareza      TEXT    NULL,
                ArmaduraPrecio      INTEGER NULL,
                ActualizadoEn       TEXT    NOT NULL
            );

            CREATE TABLE IF NOT EXISTS InventarioItems (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                PartidaId       INTEGER NOT NULL,
                Tipo            TEXT    NOT NULL,
                Nombre          TEXT    NOT NULL,
                Rareza          TEXT    NOT NULL,
                Precio          INTEGER NOT NULL,
                ValorPrincipal  REAL    NOT NULL,
                FOREIGN KEY (PartidaId) REFERENCES Partidas(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS RetosPersonaje (
                PartidaId     INTEGER NOT NULL,
                RetoId        TEXT    NOT NULL,
                CodigoCSharp  TEXT    NOT NULL,
                Completado    INTEGER NOT NULL DEFAULT 0,
                ActualizadoEn TEXT    NOT NULL,
                PRIMARY KEY (PartidaId, RetoId),
                FOREIGN KEY (PartidaId) REFERENCES Partidas(Id) ON DELETE CASCADE
            );
            """;
        cmd.ExecuteNonQuery();

        AsegurarColumna(conexion, "Partidas", "Energia", "INTEGER NOT NULL DEFAULT 50");
        AsegurarColumna(conexion, "Partidas", "EnergiaMaximo", "INTEGER NOT NULL DEFAULT 50");
        AsegurarColumna(conexion, "Partidas", "HabPersonalizadaNombre", "TEXT NULL");
        AsegurarColumna(conexion, "Partidas", "HabPersonalizadaMult", "REAL NOT NULL DEFAULT 1.4");
        AsegurarColumna(conexion, "Partidas", "HabPersonalizadaCura", "INTEGER NOT NULL DEFAULT 0");
    }

    private static void AsegurarColumna(SqliteConnection conexion, string tabla, string columna, string definicionSql)
    {
        using var check = conexion.CreateCommand();
        check.CommandText = $"PRAGMA table_info({tabla});";
        using var reader = check.ExecuteReader();
        while (reader.Read())
        {
            if (string.Equals(reader.GetString(1), columna, StringComparison.OrdinalIgnoreCase))
                return;
        }

        using var alter = conexion.CreateCommand();
        alter.CommandText = $"ALTER TABLE {tabla} ADD COLUMN {columna} {definicionSql};";
        alter.ExecuteNonQuery();
    }

    public IReadOnlyList<ResumenPartida> ListarPartidas()
    {
        var lista = new List<ResumenPartida>();
        using var conexion = AbrirConexion();
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = """
            SELECT Id, NombreHeroe, ClaseHeroe, Nivel, SalaActual, EnemigosDerrotados, ActualizadoEn
            FROM Partidas
            ORDER BY Id DESC;
            """;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new ResumenPartida(
                Id: reader.GetInt64(0),
                NombreHeroe: reader.GetString(1),
                ClaseHeroe: reader.GetString(2),
                Nivel: reader.GetInt32(3),
                SalaActual: reader.GetInt32(4),
                EnemigosDerrotados: reader.GetInt32(5),
                ActualizadoEn: reader.GetString(6)
            ));
        }

        return lista;
    }

    public long GuardarPartida(long? partidaId, Personaje heroe, int salaActual, int enemigosDerrotados)
    {
        using var conexion = AbrirConexion();
        using var tx = conexion.BeginTransaction();

        string fechaActual = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        int mana = heroe is Mago mago ? mago.Mana : 0;
        int manaMax = heroe is Mago magoMax ? magoMax.ManaMaximo : 0;
        int energia = heroe is Guerrero gEner ? gEner.Energia : 0;
        int energiaMax = heroe is Guerrero gEnerMax ? gEnerMax.EnergiaMaxima : 0;
        int armaduraNatural = heroe is Guerrero guerrero ? guerrero.Armadura : 0;
        string? habPersNombre = heroe is HeroePersonalizado hp1 ? hp1.NombreHabilidadEspecial : null;
        double habPersMult = heroe is HeroePersonalizado hp2 ? hp2.MultiplicadorHabilidad : 1.4;
        int habPersCura = heroe is HeroePersonalizado hp3 ? hp3.CuracionHabilidad : 0;

        long idGuardado;
        using (var cmd = conexion.CreateCommand())
        {
            cmd.Transaction = tx;

            if (partidaId is null)
            {
                cmd.CommandText = """
                    INSERT INTO Partidas (
                        NombreHeroe, ClaseHeroe, Nivel, Experiencia, VidaMaxima, Vida, AtaqueBase, Oro,
                        Mana, ManaMaximo, Energia, EnergiaMaximo, ArmaduraNatural, SalaActual, EnemigosDerrotados,
                        ArmaNombre, ArmaDanio, ArmaRareza, ArmaPrecio,
                        ArmaduraNombre, ArmaduraReduccion, ArmaduraRareza, ArmaduraPrecio,
                        HabPersonalizadaNombre, HabPersonalizadaMult, HabPersonalizadaCura, ActualizadoEn
                    )
                    VALUES (
                        $nombre, $clase, $nivel, $xp, $vidaMax, $vida, $atk, $oro,
                        $mana, $manaMax, $energia, $energiaMax, $armNat, $sala, $victorias,
                        $armaNombre, $armaDanio, $armaRareza, $armaPrecio,
                        $armNombre, $armRed, $armRareza, $armPrecio,
                        $habPersNombre, $habPersMult, $habPersCura, $fecha
                    );
                    SELECT last_insert_rowid();
                    """;
            }
            else
            {
                cmd.CommandText = """
                    UPDATE Partidas SET
                        NombreHeroe = $nombre,
                        ClaseHeroe = $clase,
                        Nivel = $nivel,
                        Experiencia = $xp,
                        VidaMaxima = $vidaMax,
                        Vida = $vida,
                        AtaqueBase = $atk,
                        Oro = $oro,
                        Mana = $mana,
                        ManaMaximo = $manaMax,
                        Energia = $energia,
                        EnergiaMaximo = $energiaMax,
                        ArmaduraNatural = $armNat,
                        SalaActual = $sala,
                        EnemigosDerrotados = $victorias,
                        ArmaNombre = $armaNombre,
                        ArmaDanio = $armaDanio,
                        ArmaRareza = $armaRareza,
                        ArmaPrecio = $armaPrecio,
                        ArmaduraNombre = $armNombre,
                        ArmaduraReduccion = $armRed,
                        ArmaduraRareza = $armRareza,
                        ArmaduraPrecio = $armPrecio,
                        HabPersonalizadaNombre = $habPersNombre,
                        HabPersonalizadaMult = $habPersMult,
                        HabPersonalizadaCura = $habPersCura,
                        ActualizadoEn = $fecha
                    WHERE Id = $id;
                    """;
                cmd.Parameters.AddWithValue("$id", partidaId.Value);
            }

            cmd.Parameters.AddWithValue("$nombre", heroe.Nombre);
            cmd.Parameters.AddWithValue("$clase", heroe.ClaseHeroe);
            cmd.Parameters.AddWithValue("$nivel", heroe.Nivel);
            cmd.Parameters.AddWithValue("$xp", heroe.Experiencia);
            cmd.Parameters.AddWithValue("$vidaMax", heroe.VidaMaxima);
            cmd.Parameters.AddWithValue("$vida", heroe.Vida);
            cmd.Parameters.AddWithValue("$atk", heroe.AtaqueBase);
            cmd.Parameters.AddWithValue("$oro", heroe.Oro);
            cmd.Parameters.AddWithValue("$mana", mana);
            cmd.Parameters.AddWithValue("$manaMax", manaMax);
            cmd.Parameters.AddWithValue("$energia", energia);
            cmd.Parameters.AddWithValue("$energiaMax", energiaMax);
            cmd.Parameters.AddWithValue("$armNat", armaduraNatural);
            cmd.Parameters.AddWithValue("$sala", salaActual);
            cmd.Parameters.AddWithValue("$victorias", enemigosDerrotados);

            cmd.Parameters.AddWithValue("$armaNombre", (object?)heroe.ArmaEquipada?.Nombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$armaDanio", (object?)heroe.ArmaEquipada?.DanioExtra ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$armaRareza", (object?)heroe.ArmaEquipada?.Rareza.ToString() ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$armaPrecio", (object?)heroe.ArmaEquipada?.Precio ?? DBNull.Value);

            cmd.Parameters.AddWithValue("$armNombre", (object?)heroe.ArmaduraEquipada?.Nombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$armRed", (object?)heroe.ArmaduraEquipada?.ReduccionPorcentaje ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$armRareza", (object?)heroe.ArmaduraEquipada?.Rareza.ToString() ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$armPrecio", (object?)heroe.ArmaduraEquipada?.Precio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$habPersNombre", (object?)habPersNombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$habPersMult", habPersMult);
            cmd.Parameters.AddWithValue("$habPersCura", habPersCura);
            cmd.Parameters.AddWithValue("$fecha", fechaActual);

            if (partidaId is null)
            {
                idGuardado = Convert.ToInt64(cmd.ExecuteScalar());
            }
            else
            {
                cmd.ExecuteNonQuery();
                idGuardado = partidaId.Value;
            }
        }

        using (var cmdLimpiar = conexion.CreateCommand())
        {
            cmdLimpiar.Transaction = tx;
            cmdLimpiar.CommandText = "DELETE FROM InventarioItems WHERE PartidaId = $pid;";
            cmdLimpiar.Parameters.AddWithValue("$pid", idGuardado);
            cmdLimpiar.ExecuteNonQuery();
        }

        foreach (Item item in heroe.Inventario.Objetos)
        {
            var (tipo, valorPrincipal) = item switch
            {
                Arma a => ("Arma", (double)a.DanioExtra),
                Armadura arm => ("Armadura", arm.ReduccionPorcentaje),
                Pocion p => ("Pocion", (double)p.PuntosCuracion),
                _ => ("Desconocido", 0.0)
            };

            if (tipo == "Desconocido")
                continue;

            using var cmdItem = conexion.CreateCommand();
            cmdItem.Transaction = tx;
            cmdItem.CommandText = """
                INSERT INTO InventarioItems (PartidaId, Tipo, Nombre, Rareza, Precio, ValorPrincipal)
                VALUES ($pid, $tipo, $nombre, $rareza, $precio, $valor);
                """;
            cmdItem.Parameters.AddWithValue("$pid", idGuardado);
            cmdItem.Parameters.AddWithValue("$tipo", tipo);
            cmdItem.Parameters.AddWithValue("$nombre", item.Nombre);
            cmdItem.Parameters.AddWithValue("$rareza", item.Rareza.ToString());
            cmdItem.Parameters.AddWithValue("$precio", item.Precio);
            cmdItem.Parameters.AddWithValue("$valor", valorPrincipal);
            cmdItem.ExecuteNonQuery();
        }

        tx.Commit();
        return idGuardado;
    }

    public PartidaCargada? CargarPartida(long partidaId)
    {
        using var conexion = AbrirConexion();

        Personaje? heroe = null;
        int salaActual = 1;
        int victorias = 0;

        using (var cmd = conexion.CreateCommand())
        {
            cmd.CommandText = """
                SELECT NombreHeroe, ClaseHeroe, Nivel, Experiencia, VidaMaxima, Vida, AtaqueBase, Oro,
                       Mana, ManaMaximo, Energia, EnergiaMaximo, ArmaduraNatural, SalaActual, EnemigosDerrotados,
                       ArmaNombre, ArmaDanio, ArmaRareza, ArmaPrecio,
                       ArmaduraNombre, ArmaduraReduccion, ArmaduraRareza, ArmaduraPrecio,
                       HabPersonalizadaNombre, HabPersonalizadaMult, HabPersonalizadaCura
                FROM Partidas
                WHERE Id = $id;
                """;
            cmd.Parameters.AddWithValue("$id", partidaId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            string nombre = reader.GetString(0);
            string clase = reader.GetString(1);
            int nivel = reader.GetInt32(2);
            int xp = reader.GetInt32(3);
            int vidaMax = reader.GetInt32(4);
            int vida = reader.GetInt32(5);
            int atk = reader.GetInt32(6);
            int oro = reader.GetInt32(7);
            int mana = reader.GetInt32(8);
            int manaMax = reader.GetInt32(9);
            int energia = reader.GetInt32(10);
            int energiaMax = reader.GetInt32(11);
            int armNat = reader.GetInt32(12);
            salaActual = reader.GetInt32(13);
            victorias = reader.GetInt32(14);

            string? habPersNom = reader.IsDBNull(23) ? null : reader.GetString(23);
            double habPersMult = reader.IsDBNull(24) ? 1.4 : reader.GetDouble(24);
            int habPersCura = reader.IsDBNull(25) ? 0 : reader.GetInt32(25);

            heroe = clase switch
            {
                "Mago" => new Mago(nombre),
                "Arquero" => new Arquero(nombre),
                "Guerrero" => new Guerrero(nombre),
                _ => CreadorHeroePorComando.InstanciarSubclaseSiExiste(clase, nombre)
                     ?? new HeroePersonalizado(nombre, clase, vidaMax, atk, habPersNom, habPersMult, habPersCura)
            };

            heroe.RestaurarProgreso(nivel, xp, vidaMax, vida, atk, oro);
            if (heroe is Guerrero guerrero)
            {
                guerrero.RestaurarArmaduraNatural(armNat);
                guerrero.RestaurarEnergia(energiaMax, energia);
            }
            else if (heroe is Mago mago)
            {
                mago.RestaurarMana(manaMax, mana);
            }

            if (!reader.IsDBNull(15))
            {
                var rarezaArma = ParsearRareza(reader.GetString(17));
                heroe.EquiparArma(new Arma(
                    reader.GetString(15),
                    reader.GetInt32(16),
                    rarezaArma,
                    reader.GetInt32(18)));
            }

            if (!reader.IsDBNull(19))
            {
                var rarezaArm = ParsearRareza(reader.GetString(21));
                heroe.EquiparArmadura(new Armadura(
                    reader.GetString(19),
                    reader.GetDouble(20),
                    rarezaArm,
                    reader.GetInt32(22)));
            }
        }

        using (var cmdItems = conexion.CreateCommand())
        {
            cmdItems.CommandText = """
                SELECT Tipo, Nombre, Rareza, Precio, ValorPrincipal
                FROM InventarioItems
                WHERE PartidaId = $pid
                ORDER BY Id ASC;
                """;
            cmdItems.Parameters.AddWithValue("$pid", partidaId);

            using var reader = cmdItems.ExecuteReader();
            while (reader.Read())
            {
                string tipo = reader.GetString(0);
                string nombreItem = reader.GetString(1);
                Rareza rareza = ParsearRareza(reader.GetString(2));
                int precio = reader.GetInt32(3);
                double valor = reader.GetDouble(4);

                Item? item = tipo switch
                {
                    "Arma" => new Arma(nombreItem, (int)Math.Round(valor), rareza, precio),
                    "Armadura" => new Armadura(nombreItem, valor, rareza, precio),
                    "Pocion" => new Pocion(nombreItem, (int)Math.Round(valor), rareza, precio),
                    _ => null
                };

                if (item is not null)
                    heroe.Inventario.Agregar(item);
            }
        }

        IReadOnlyDictionary<string, RetoGuardadoPersonaje> retosGuardados = ObtenerRetosPersonaje(partidaId);
        if (retosGuardados.Count > 0)
            CompiladorRetosRoslyn.AplicarRetosGuardados(heroe, retosGuardados);

        return new PartidaCargada(partidaId, heroe, salaActual, victorias);
    }

    public void GuardarRetoPersonaje(long partidaId, string retoId, string codigoCSharp, bool completado)
    {
        using var conexion = AbrirConexion();
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = """
            INSERT INTO RetosPersonaje (PartidaId, RetoId, CodigoCSharp, Completado, ActualizadoEn)
            VALUES ($pid, $rid, $codigo, $ok, $fecha)
            ON CONFLICT(PartidaId, RetoId) DO UPDATE SET
                CodigoCSharp = excluded.CodigoCSharp,
                Completado = excluded.Completado,
                ActualizadoEn = excluded.ActualizadoEn;
            """;
        cmd.Parameters.AddWithValue("$pid", partidaId);
        cmd.Parameters.AddWithValue("$rid", retoId);
        cmd.Parameters.AddWithValue("$codigo", codigoCSharp);
        cmd.Parameters.AddWithValue("$ok", completado ? 1 : 0);
        cmd.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        cmd.ExecuteNonQuery();
    }

    public Dictionary<string, RetoGuardadoPersonaje> ObtenerRetosPersonaje(long partidaId)
    {
        var dic = new Dictionary<string, RetoGuardadoPersonaje>(StringComparer.OrdinalIgnoreCase);
        using var conexion = AbrirConexion();
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = """
            SELECT RetoId, CodigoCSharp, Completado, ActualizadoEn
            FROM RetosPersonaje
            WHERE PartidaId = $pid;
            """;
        cmd.Parameters.AddWithValue("$pid", partidaId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            string retoId = reader.GetString(0);
            dic[retoId] = new RetoGuardadoPersonaje(
                retoId,
                reader.GetString(1),
                reader.GetInt32(2) != 0,
                reader.GetString(3));
        }

        return dic;
    }

    public void LimpiarRetosPersonaje(long partidaId)
    {
        using var conexion = AbrirConexion();
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = "DELETE FROM RetosPersonaje WHERE PartidaId = $pid;";
        cmd.Parameters.AddWithValue("$pid", partidaId);
        cmd.ExecuteNonQuery();
    }

    public bool EliminarPartida(long partidaId)
    {
        using var conexion = AbrirConexion();
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = "DELETE FROM Partidas WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", partidaId);
        return cmd.ExecuteNonQuery() > 0;
    }

    private static Rareza ParsearRareza(string valor)
        => Enum.TryParse<Rareza>(valor, ignoreCase: true, out Rareza parsed) ? parsed : Rareza.Comun;
}
