using System.Text;

namespace RpgConsola.Engine;

public sealed record DefinicionRetoVivo(
    string Id,
    string Titulo,
    string RutaRelativaArchivo,
    string FiltroTest,
    string MarcadorInicio,
    string? MarcadorFin,
    string Descripcion);

public sealed record ResultadoValidacionReto(
    bool Compilo,
    bool TestSuperado,
    bool CambiosConservados,
    string Salida);

/// <summary>
/// Catálogo oficial de los 6 retos TODO y extractor de plantillas desde los archivos fuente,
/// usado por el Taller en Vivo por personaje (Consola y WinForms).
/// </summary>
public static class ServicioRetosEnVivo
{
    public static string? EncontrarRaizSolucion(string? directorioInicial = null)
    {
        string? dir = directorioInicial ?? AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (File.Exists(Path.Combine(dir, "GuiaPooRpg.sln")))
                return dir;
            dir = Directory.GetParent(dir)?.FullName;
        }
        return null;
    }

    public static IReadOnlyList<DefinicionRetoVivo> ObtenerCatalogo() => new[]
    {
        new DefinicionRetoVivo(
            "Reto1",
            "Reto 1 — Subida de Nivel (Encapsulamiento)",
            Path.Combine("ejercicio-final", "Models", "Personaje.cs"),
            "Reto1_SubirDeNivel",
            "protected virtual void SubirDeNivel()",
            null,
            "Incrementa Nivel (+1), VidaMaxima (+20), AtaqueBase (+4) y restaura Vida = VidaMaxima."),
        new DefinicionRetoVivo(
            "Reto2A",
            "Reto 2A — Mago: Bola de Fuego (Polimorfismo)",
            Path.Combine("ejercicio-final", "Models", "Mago.cs"),
            "Reto2A_Mago",
            "public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)",
            null,
            "Si Mana < 20 usa Atacar(objetivo); si tiene maná, resta 20 y causa AtaqueTotal * 2 + 12."),
        new DefinicionRetoVivo(
            "Reto2B",
            "Reto 2B — Arquero: Flecha Precisa (Polimorfismo)",
            Path.Combine("ejercicio-final", "Models", "Arquero.cs"),
            "Reto2B_Arquero",
            "public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)",
            null,
            "Usa _rng.NextDouble() < ProbabilidadCritico: 2.5x en crítico o 1.3x normal."),
        new DefinicionRetoVivo(
            "Reto3",
            "Reto 3 — Poción: Usar (Interfaz IUsable)",
            Path.Combine("ejercicio-final", "Items", "Pocion.cs"),
            "Reto3_Pocion",
            "public string Usar(Personaje usuario)",
            null,
            "Llama a usuario.Curar(PuntosCuracion) y devuelve un mensaje con los HP recuperados."),
        new DefinicionRetoVivo(
            "Reto4A",
            "Reto 4A — Inventario: Filtrar por Tipo (LINQ)",
            Path.Combine("ejercicio-final", "Models", "Inventario.cs"),
            "Reto4_Inventario",
            "public IEnumerable<TSubtipo> ObtenerPorTipo<TSubtipo>()",
            null,
            "Devuelve _objetos.OfType<TSubtipo>() usando LINQ."),
        new DefinicionRetoVivo(
            "Reto4B",
            "Reto 4B — Inventario: Valor Total (LINQ)",
            Path.Combine("ejercicio-final", "Models", "Inventario.cs"),
            "Reto4_Inventario",
            "public int ValorTotal()",
            null,
            "Devuelve _objetos.Sum(item => item.Precio) usando LINQ."),
        new DefinicionRetoVivo(
            "Reto5",
            "Reto 5 — Evento EnemigoDerrotado (Observer)",
            Path.Combine("ejercicio-final", "Engine", "MotorCombate.cs"),
            "Reto5_MotorCombate",
            "// TODO (RETO 5 - Eventos y Desacoplamiento):",
            "return true;",
            "Dispara EnemigoDerrotado?.Invoke(heroe, enemigo); antes de return true;"),
        new DefinicionRetoVivo(
            "Reto6",
            "Reto 6 — Armadura: Forja Porcentual (Math.Clamp)",
            Path.Combine("ejercicio-final", "Items", "Armadura.cs"),
            "Reto6_Armadura",
            "public bool Mejorar(double incrementoPorcentaje)",
            null,
            "Valida incremento > 0 y tope ReduccionMaxima; suma incremento y devuelve si mejoró.")
    };

    public static string ExtraerBloqueEditable(string raizSolucion, DefinicionRetoVivo reto)
    {
        string ruta = Path.Combine(raizSolucion, reto.RutaRelativaArchivo);
        string contenido = File.ReadAllText(ruta, Encoding.UTF8);
        (int inicio, int longitud) = LocalizarRangoBloque(contenido, reto);
        return contenido.Substring(inicio, longitud);
    }

    private static (int Inicio, int Longitud) LocalizarRangoBloque(string contenido, DefinicionRetoVivo reto)
    {
        int idxFirma = contenido.IndexOf(reto.MarcadorInicio, StringComparison.Ordinal);
        if (idxFirma < 0)
            throw new InvalidOperationException($"No se encontró '{reto.MarcadorInicio}' en {reto.RutaRelativaArchivo}.");

        int inicioLinea = contenido.LastIndexOf('\n', idxFirma);
        inicioLinea = inicioLinea < 0 ? 0 : inicioLinea + 1;

        if (reto.MarcadorFin is not null)
        {
            int idxFin = contenido.IndexOf(reto.MarcadorFin, idxFirma, StringComparison.Ordinal);
            if (idxFin < 0)
                throw new InvalidOperationException($"No se encontró el cierre '{reto.MarcadorFin}' en {reto.RutaRelativaArchivo}.");

            return (inicioLinea, (idxFin + reto.MarcadorFin.Length) - inicioLinea);
        }

        int llaveApertura = contenido.IndexOf('{', idxFirma);
        if (llaveApertura < 0)
            throw new InvalidOperationException($"No se encontró llave de apertura para {reto.Id}.");

        int profundidad = 0;
        bool enCadena = false;
        bool enComentarioLinea = false;
        bool enComentarioBloque = false;

        for (int i = llaveApertura; i < contenido.Length; i++)
        {
            char c = contenido[i];
            char sig = i + 1 < contenido.Length ? contenido[i + 1] : '\0';

            if (enComentarioLinea)
            {
                if (c == '\n') enComentarioLinea = false;
                continue;
            }
            if (enComentarioBloque)
            {
                if (c == '*' && sig == '/') { enComentarioBloque = false; i++; }
                continue;
            }
            if (enCadena)
            {
                if (c == '\\') { i++; continue; }
                if (c == '"') enCadena = false;
                continue;
            }

            if (c == '/' && sig == '/') { enComentarioLinea = true; i++; continue; }
            if (c == '/' && sig == '*') { enComentarioBloque = true; i++; continue; }
            if (c == '"') { enCadena = true; continue; }

            if (c == '{')
            {
                profundidad++;
            }
            else if (c == '}')
            {
                profundidad--;
                if (profundidad == 0)
                    return (inicioLinea, (i + 1) - inicioLinea);
            }
        }

        throw new InvalidOperationException($"No se encontró llave de cierre balanceada para {reto.Id}.");
    }
}
