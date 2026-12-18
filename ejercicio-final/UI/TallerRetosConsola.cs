using System.Diagnostics;
using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Models;

namespace RpgConsola.UI;

/// <summary>
/// Taller interactivo por consola que compila y guarda retos en SQLite
/// únicamente para el personaje actual, activándolos al instante en memoria.
/// </summary>
public static class TallerRetosConsola
{
    public static void Ejecutar(
        RepositorioPartidas repositorio,
        long partidaId,
        Personaje heroe,
        string? raizSolucion,
        Func<string?> leerLinea)
    {
        IReadOnlyList<DefinicionRetoVivo> catalogo = ServicioRetosEnVivo.ObtenerCatalogo();

        while (true)
        {
            Dictionary<string, RetoGuardadoPersonaje> guardados = repositorio.ObtenerRetosPersonaje(partidaId);

            Console.WriteLine($"\n🧩 RETOS EN VIVO DE {heroe.Nombre.ToUpperInvariant()} (SOLO PARA ESTE PERSONAJE)");
            for (int i = 0; i < catalogo.Count; i++)
            {
                DefinicionRetoVivo r = catalogo[i];
                bool ok = heroe.RetosActivos.RetosActivosIds.Contains(r.Id);
                string marca = ok ? "✅" : "⏳";
                Console.WriteLine($"  {i + 1}) {marca} {r.Titulo}");
            }
            Console.WriteLine("  9) 🧹 Reiniciar retos guardados de este personaje");
            Console.WriteLine("  0) ↩️  Volver al juego");
            Console.Write("Elige una opción: ");

            string? opcion = leerLinea();
            if (opcion is null || opcion == "0")
                return;

            if (opcion == "9")
            {
                repositorio.LimpiarRetosPersonaje(partidaId);
                heroe.ReiniciarRetosPersonalizados();
                Console.WriteLine($"🧹 Todos los retos de {heroe.Nombre} fueron reiniciados a pendiente (0/{catalogo.Count}).");
                continue;
            }

            if (!int.TryParse(opcion, out int idx) || idx < 1 || idx > catalogo.Count)
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            DefinicionRetoVivo reto = catalogo[idx - 1];
            ResolverRetoParaPersonaje(repositorio, partidaId, heroe, reto, guardados, raizSolucion, leerLinea);
        }
    }

    private static void ResolverRetoParaPersonaje(
        RepositorioPartidas repositorio,
        long partidaId,
        Personaje heroe,
        DefinicionRetoVivo reto,
        IReadOnlyDictionary<string, RetoGuardadoPersonaje> guardados,
        string? raizSolucion,
        Func<string?> leerLinea)
    {
        string plantilla = ObtenerCodigoBase(reto, guardados, raizSolucion);

        Console.WriteLine($"\n📘 {reto.Titulo}");
        Console.WriteLine($"Objetivo: {reto.Descripcion}");
        Console.WriteLine("--- Código actual de este personaje ---");
        Console.WriteLine(plantilla);
        Console.WriteLine("---------------------------------------");
        Console.WriteLine("1) ✏️  Escribir/pegar código aquí (termina escribiendo una línea con: FIN)");
        Console.WriteLine("2) 📂 Abrir borrador temporal en editor externo y compilar al volver");
        Console.WriteLine("0) ↩️  Cancelar");
        Console.Write("Elige: ");

        string? modo = leerLinea();
        string? nuevoCodigo = null;

        if (modo == "1")
        {
            Console.WriteLine("Pega o escribe el método completo y al final escribe FIN en una línea nueva:");
            var lineas = new List<string>();
            while (true)
            {
                string? l = leerLinea();
                if (l is null || l.Trim().Equals("FIN", StringComparison.OrdinalIgnoreCase))
                    break;
                lineas.Add(l);
            }
            nuevoCodigo = string.Join(Environment.NewLine, lineas);
        }
        else if (modo == "2")
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"rpg_pj{partidaId}_{reto.Id}.cs");
            File.WriteAllText(tempFile, plantilla);
            try
            {
                Process.Start(new ProcessStartInfo { FileName = tempFile, UseShellExecute = true });
                Console.WriteLine($"📂 Edita y guarda '{tempFile}', luego pulsa [Enter] para compilar en vivo...");
                leerLinea();
                nuevoCodigo = File.ReadAllText(tempFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ No se pudo abrir el editor: {ex.Message}");
                return;
            }
        }
        else
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(nuevoCodigo))
            return;

        Console.WriteLine("⚡ Compilando en memoria con Roslyn...");
        ResultadoValidacionReto res = CompiladorRetosRoslyn.CompilarProbarYActivar(heroe, reto.Id, nuevoCodigo);
        Console.WriteLine(res.Salida);

        if (res.Compilo && res.TestSuperado)
        {
            repositorio.GuardarRetoPersonaje(partidaId, reto.Id, nuevoCodigo, completado: true);
            Console.WriteLine($"💾 Reto '{reto.Id}' guardado en SQLite exclusivamente para {heroe.Nombre}. ¡Ya está activo en esta sesión!");
        }
        else
        {
            Console.WriteLine("⚠️ El reto no pasó la validación; no se guardó para evitar errores en este personaje.");
        }
    }

    private static string ObtenerCodigoBase(
        DefinicionRetoVivo reto,
        IReadOnlyDictionary<string, RetoGuardadoPersonaje> guardados,
        string? raizSolucion)
    {
        if (guardados.TryGetValue(reto.Id, out RetoGuardadoPersonaje? previo) && !string.IsNullOrWhiteSpace(previo.CodigoCSharp))
            return previo.CodigoCSharp;

        if (raizSolucion is not null)
        {
            try { return ServicioRetosEnVivo.ExtraerBloqueEditable(raizSolucion, reto); }
            catch { }
        }

        return $"// Escribe aquí tu implementación para {reto.Titulo}";
    }
}
