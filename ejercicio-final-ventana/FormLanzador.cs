using System.Diagnostics;
using RpgConsola.Data;

namespace RpgVentana;

/// <summary>
/// Lanzador gráfico para elegir entre Modo Ventana, Modo Consola, Pruebas Unitarias o Guía.
/// </summary>
public class FormLanzador : Form
{
    private readonly RepositorioPartidas _repositorio;
    private readonly string _rutaDb;
    private readonly Label _lblEstadoGuardado;
    private readonly Button _btnConfigAudio;

    public FormLanzador(RepositorioPartidas repositorio, string rutaDb)
    {
        _repositorio = repositorio;
        _rutaDb = rutaDb;

        Text = "Las Crónicas de C# — Lanzador";
        ClientSize = new Size(520, 495);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(20, 22, 30);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 10f);

        var lblTitulo = new Label
        {
            Text = "⚔️  LAS CRÓNICAS DE C#",
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = Color.FromArgb(245, 198, 92),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(20, 22, 480, 42)
        };

        var lblSubtitulo = new Label
        {
            Text = "Guía Interactiva de POO en C# — Elige cómo iniciar",
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(165, 175, 195),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(20, 64, 480, 26)
        };

        _lblEstadoGuardado = new Label
        {
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(130, 210, 160),
            Font = new Font("Segoe UI", 9.5f),
            Bounds = new Rectangle(20, 96, 480, 24)
        };

        var btnVentana = CrearBoton(
            "🖥️  Jugar en Modo Ventana (Aventura RPG)",
            Color.FromArgb(46, 118, 210),
            new Rectangle(60, 134, 400, 48));
        btnVentana.Click += (_, _) => AbrirModoVentana();

        var btnPvp = CrearBoton(
            "⚔️  Duelo 1v1 PvP (Local / LAN WiFi)",
            Color.FromArgb(148, 72, 42),
            new Rectangle(60, 192, 400, 46));
        btnPvp.Click += (_, _) => AbrirModoPvp();

        var btnConsola = CrearBoton(
            "⌨️  Jugar en Modo Consola (Terminal)",
            Color.FromArgb(42, 48, 64),
            new Rectangle(60, 248, 400, 44));
        btnConsola.Click += (_, _) => LanzarModoConsola();

        var btnTests = CrearBoton(
            "🧪  Ejecutar Pruebas de Retos (dotnet test)",
            Color.FromArgb(42, 48, 64),
            new Rectangle(60, 302, 400, 44));
        btnTests.Click += (_, _) => LanzarPruebas();

        var btnGuia = CrearBoton(
            "📖  Abrir README / Guía",
            Color.FromArgb(35, 40, 54),
            new Rectangle(60, 358, 240, 40));
        btnGuia.Click += (_, _) => AbrirGuia();

        var btnSalir = CrearBoton(
            "🚪 Salir",
            Color.FromArgb(95, 42, 48),
            new Rectangle(312, 358, 148, 40));
        btnSalir.Click += (_, _) => Close();

        _btnConfigAudio = CrearBoton(
            string.Empty,
            Color.FromArgb(35, 40, 54),
            new Rectangle(60, 406, 400, 34));
        _btnConfigAudio.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _btnConfigAudio.Click += (_, _) => AbrirConfiguracionAudio();

        var lblPie = new Label
        {
            Text = "Base compartida SQLite: ejercicio-final/bd/rpg_guardado.db",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(120, 128, 145),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(20, 448, 480, 24)
        };

        Controls.AddRange(new Control[]
        {
            lblTitulo, lblSubtitulo, _lblEstadoGuardado,
            btnVentana, btnPvp, btnConsola, btnTests, btnGuia, btnSalir,
            _btnConfigAudio, lblPie
        });

        ActualizarEstadoGuardado();
    }

    private Button CrearBoton(string texto, Color fondo, Rectangle bounds)
    {
        var btn = new Button
        {
            Text = texto,
            BackColor = fondo,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Bounds = bounds
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(75, 84, 108);
        btn.FlatAppearance.BorderSize = 1;
        return btn;
    }

    private void ActualizarEstadoGuardado()
    {
        ActualizarTextoBotonAudio();

        int total = _repositorio.ListarPartidas().Count;
        _lblEstadoGuardado.Text = total switch
        {
            0 => "📭 Sin partidas guardadas aún — ¡Crea tu primer héroe!",
            1 => "💾 Hay 1 partida guardada lista para continuar",
            _ => $"💾 Hay {total} partidas guardadas listas para continuar"
        };
    }

    private void AbrirModoVentana()
    {
        Hide();
        try
        {
            Program.EjecutarModoVentana(_repositorio);
        }
        finally
        {
            ActualizarEstadoGuardado();
            Show();
            Activate();
        }
    }

    private void AbrirModoPvp()
    {
        Hide();
        try
        {
            using var config = new FormConfigurarPvp(_repositorio);
            config.ShowDialog();
        }
        finally
        {
            ActualizarEstadoGuardado();
            Show();
            Activate();
        }
    }

    private void LanzarModoConsola()
    {
        string? raiz = Program.ObtenerRaizSolucion();
        if (raiz is null)
        {
            MessageBox.Show(
                "No se encontró la carpeta raíz del proyecto (GuiaPooRpg.sln).",
                "Lanzador",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        string csprojConsola = Path.Combine(raiz, "ejercicio-final", "RpgConsola.csproj");
        string dotnetCmd = ObtenerRutaDotnet();
        string comando = $"chcp 65001 >nul && {dotnetCmd} run --project \"{csprojConsola}\" -- --db \"{_rutaDb}\"";

        // Silencia el lanzador al abrir consola para evitar dos pistas 8-bit superpuestas
        Program.Musica.Detener();
        ActualizarTextoBotonAudio();

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/k {comando}",
                WorkingDirectory = Path.Combine(raiz, "ejercicio-final"),
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo abrir la terminal: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LanzarPruebas()
    {
        string? raiz = Program.ObtenerRaizSolucion();
        if (raiz is null)
            return;

        string sln = Path.Combine(raiz, "GuiaPooRpg.sln");
        string dotnetCmd = ObtenerRutaDotnet();
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/k chcp 65001 >nul && {dotnetCmd} test \"{sln}\" --nologo",
                WorkingDirectory = raiz,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudieron ejecutar las pruebas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string ObtenerRutaDotnet()
    {
        const string rutaPorDefecto = @"C:\Program Files\dotnet\dotnet.exe";
        return File.Exists(rutaPorDefecto) ? $"\"{rutaPorDefecto}\"" : "dotnet";
    }

    private void AbrirConfiguracionAudio()
    {
        using var conf = new FormConfiguracionAudio(Program.Musica);
        conf.ShowDialog(this);
        ActualizarTextoBotonAudio();
    }

    private void ActualizarTextoBotonAudio()
    {
        _btnConfigAudio.Text = Program.Musica.EstaReproduciendo
            ? $"⚙️  Configuración de Audio — 🔊 Vol. {Program.Musica.NivelVolumen}/10"
            : $"⚙️  Configuración de Audio — 🔇 Silenciada";
    }

    private void AbrirGuia()
    {
        string? raiz = Program.ObtenerRaizSolucion();
        if (raiz is null)
            return;

        Hide();
        try
        {
            using var visor = new FormVisorGuia(raiz, "README.md");
            visor.ShowDialog();
        }
        finally
        {
            Show();
            Activate();
        }
    }
}
