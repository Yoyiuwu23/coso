using RpgConsola.Data;

namespace RpgVentana;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        string rutaDb = ObtenerRutaDbCompartida();
        var repositorio = new RepositorioPartidas(rutaDb);

        if (args.Contains("--ventana", StringComparer.OrdinalIgnoreCase))
        {
            EjecutarModoVentana(repositorio);
            return;
        }

        Application.Run(new FormLanzador(repositorio, rutaDb));
    }

    internal static void EjecutarModoVentana(RepositorioPartidas repositorio)
    {
        using var inicio = new FormInicioPartida(repositorio);
        if (inicio.ShowDialog() != DialogResult.OK || inicio.PartidaSeleccionada is null)
            return;

        using var juego = new FormJuego(repositorio, inicio.PartidaSeleccionada);
        juego.ShowDialog();
    }

    internal static string? ObtenerRaizSolucion()
    {
        string? dir = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (File.Exists(Path.Combine(dir, "GuiaPooRpg.sln")))
                return dir;
            dir = Directory.GetParent(dir)?.FullName;
        }
        return null;
    }

    internal static string ObtenerRutaDbCompartida()
    {
        string? raiz = ObtenerRaizSolucion();
        return raiz is not null
            ? Path.Combine(raiz, "rpg_guardado.db")
            : Path.Combine(AppContext.BaseDirectory, "rpg_guardado.db");
    }
}
