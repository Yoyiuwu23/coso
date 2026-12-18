using RpgConsola.Audio;
using RpgConsola.Data;
using RpgConsola.Engine;

namespace RpgVentana;

internal static class Program
{
    internal static ReproductorMusica8Bits Musica { get; } = new();

    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Musica.IniciarBucle();

        try
        {
            string rutaDb = ObtenerValorArg(args, "--db") ?? ObtenerRutaDbCompartida();
            var repositorio = new RepositorioPartidas(rutaDb);

            if (long.TryParse(ObtenerValorArg(args, "--partida"), out long partidaId))
            {
                PartidaCargada? cargada = repositorio.CargarPartida(partidaId);
                if (cargada is not null)
                {
                    using var juegoDirecto = new FormJuego(repositorio, cargada);
                    juegoDirecto.ShowDialog();
                    return;
                }
            }

            if (args.Contains("--ventana", StringComparer.OrdinalIgnoreCase))
            {
                EjecutarModoVentana(repositorio);
                return;
            }

            Application.Run(new FormLanzador(repositorio, rutaDb));
        }
        finally
        {
            Musica.Dispose();
        }
    }

    internal static void EjecutarModoVentana(RepositorioPartidas repositorio)
    {
        using var inicio = new FormInicioPartida(repositorio);
        if (inicio.ShowDialog() != DialogResult.OK || inicio.PartidaSeleccionada is null)
            return;

        using var juego = new FormJuego(repositorio, inicio.PartidaSeleccionada);
        juego.ShowDialog();
    }

    private static string? ObtenerValorArg(string[] args, string bandera)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], bandera, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(args[i + 1]))
            {
                return args[i + 1];
            }
        }
        return null;
    }

    internal static string? ObtenerRaizSolucion()
        => ServicioRetosEnVivo.EncontrarRaizSolucion();

    internal static string ObtenerRutaDbCompartida()
    {
        string? raiz = ObtenerRaizSolucion();
        return raiz is not null
            ? Path.Combine(raiz, "rpg_guardado.db")
            : Path.Combine(AppContext.BaseDirectory, "rpg_guardado.db");
    }
}
