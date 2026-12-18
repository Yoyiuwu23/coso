using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgVentana;

/// <summary>
/// Pantalla inicial en modo ventana para continuar una partida SQLite o crear un héroe nuevo.
/// </summary>
public class FormInicioPartida : Form
{
    private readonly RepositorioPartidas _repositorio;
    private readonly ListBox _lstPartidas;
    private readonly Button _btnContinuar;
    private readonly Button _btnEliminar;
    private readonly TextBox _txtNombre;
    private readonly RadioButton _rbGuerrero;
    private readonly RadioButton _rbMago;
    private readonly RadioButton _rbArquero;
    private readonly TextBox _txtComando;
    private IReadOnlyList<ResumenPartida> _partidas = Array.Empty<ResumenPartida>();

    public PartidaCargada? PartidaSeleccionada { get; private set; }

    public FormInicioPartida(RepositorioPartidas repositorio)
    {
        _repositorio = repositorio;

        Text = "Las Crónicas de C# — Seleccionar o Crear Partida";
        ClientSize = new Size(748, 456);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(20, 22, 30);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        // Panel izquierdo: partidas guardadas en SQLite
        var grpContinuar = new GroupBox
        {
            Text = "💾 Continuar Partida Guardada",
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(16, 14, 345, 428)
        };

        _lstPartidas = new ListBox
        {
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(12, 26, 320, 334)
        };
        _lstPartidas.DoubleClick += (_, _) => ContinuarSeleccionada();

        _btnContinuar = new Button
        {
            Text = "▶️ Continuar",
            BackColor = Color.FromArgb(46, 118, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(12, 372, 185, 38)
        };
        _btnContinuar.Click += (_, _) => ContinuarSeleccionada();

        _btnEliminar = new Button
        {
            Text = "🗑️ Eliminar",
            BackColor = Color.FromArgb(135, 48, 55),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Bounds = new Rectangle(207, 372, 125, 38)
        };
        _btnEliminar.Click += (_, _) => EliminarSeleccionada();

        grpContinuar.Controls.AddRange(new Control[] { _lstPartidas, _btnContinuar, _btnEliminar });

        // Panel derecho: crear nueva partida
        var grpNueva = new GroupBox
        {
            Text = "🆕 Nueva Partida",
            ForeColor = Color.FromArgb(130, 210, 160),
            Bounds = new Rectangle(376, 14, 356, 428)
        };

        var lblNombre = new Label
        {
            Text = "Nombre del héroe:",
            ForeColor = Color.FromArgb(215, 220, 232),
            Bounds = new Rectangle(14, 32, 290, 22)
        };

        _txtNombre = new TextBox
        {
            Text = "Aldric",
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(14, 58, 298, 28)
        };

        var lblClase = new Label
        {
            Text = "Elige tu clase:",
            ForeColor = Color.FromArgb(215, 220, 232),
            Bounds = new Rectangle(14, 102, 290, 22)
        };

        _rbGuerrero = new RadioButton
        {
            Text = "🛡️ Guerrero (130 HP, 50 Energía, Armadura, Golpe Devastador)",
            ForeColor = Color.White,
            Checked = true,
            Bounds = new Rectangle(14, 130, 300, 36)
        };

        _rbMago = new RadioButton
        {
            Text = "🔥 Mago (90 HP, 60 Maná, Bola de Fuego — Reto 2A)",
            ForeColor = Color.White,
            Bounds = new Rectangle(14, 174, 300, 36)
        };

        _rbArquero = new RadioButton
        {
            Text = "🏹 Arquero (105 HP, 60% Crítico — Reto 2B)",
            ForeColor = Color.White,
            Bounds = new Rectangle(14, 218, 300, 36)
        };

        var lblComando = new Label
        {
            Text = "⌨️ O crear héroe por comando (ej. Paladín):",
            ForeColor = Color.FromArgb(245, 198, 92),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Bounds = new Rectangle(14, 260, 328, 20)
        };

        _txtComando = new TextBox
        {
            PlaceholderText = CreadorHeroePorComando.EjemploComando,
            BackColor = Color.FromArgb(16, 19, 28),
            ForeColor = Color.FromArgb(145, 225, 175),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5f),
            Bounds = new Rectangle(14, 284, 232, 26)
        };
        _txtComando.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CrearPorComando();
            }
        };

        var btnComando = new Button
        {
            Text = "⚡ Crear",
            BackColor = Color.FromArgb(118, 72, 165),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Bounds = new Rectangle(252, 283, 90, 28)
        };
        btnComando.Click += (_, _) => CrearPorComando();

        var lblTipComando = new Label
        {
            Text = "Ej: /crear Paladin Uther  |  /crear Paladin Uther hp=145 atk=16",
            ForeColor = Color.FromArgb(165, 175, 195),
            Font = new Font("Segoe UI", 8f),
            Bounds = new Rectangle(14, 315, 328, 32)
        };

        var btnCrear = new Button
        {
            Text = "⚔️ Comenzar Aventura",
            BackColor = Color.FromArgb(46, 145, 92),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Bounds = new Rectangle(14, 372, 328, 38)
        };
        btnCrear.Click += (_, _) => CrearNuevaPartida();

        grpNueva.Controls.AddRange(new Control[]
        {
            lblNombre, _txtNombre, lblClase, _rbGuerrero, _rbMago, _rbArquero,
            lblComando, _txtComando, btnComando, lblTipComando, btnCrear
        });

        Controls.AddRange(new Control[] { grpContinuar, grpNueva });
        CargarListaPartidas();
    }

    private void CargarListaPartidas()
    {
        _partidas = _repositorio.ListarPartidas();
        _lstPartidas.Items.Clear();

        foreach (ResumenPartida p in _partidas)
        {
            _lstPartidas.Items.Add($"{p.NombreHeroe} ({p.ClaseHeroe} Nv.{p.Nivel}) — Sala {p.SalaActual} | {p.ActualizadoEn}");
        }

        bool hayRegistros = _partidas.Count > 0;
        _btnContinuar.Enabled = hayRegistros;
        _btnEliminar.Enabled = hayRegistros;
        if (hayRegistros)
            _lstPartidas.SelectedIndex = 0;
    }

    private void ContinuarSeleccionada()
    {
        int idx = _lstPartidas.SelectedIndex;
        if (idx < 0 || idx >= _partidas.Count)
            return;

        PartidaCargada? cargada = _repositorio.CargarPartida(_partidas[idx].Id);
        if (cargada is null)
        {
            MessageBox.Show("No se pudo cargar la partida seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        PartidaSeleccionada = cargada;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void EliminarSeleccionada()
    {
        int idx = _lstPartidas.SelectedIndex;
        if (idx < 0 || idx >= _partidas.Count)
            return;

        ResumenPartida elegida = _partidas[idx];
        var confirm = MessageBox.Show(
            $"¿Eliminar la partida de '{elegida.NombreHeroe}' (Sala {elegida.SalaActual})?",
            "Confirmar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _repositorio.EliminarPartida(elegida.Id);
            CargarListaPartidas();
        }
    }

    private void CrearNuevaPartida()
    {
        string nombre = string.IsNullOrWhiteSpace(_txtNombre.Text) ? "Aventurero" : _txtNombre.Text.Trim();
        Personaje heroe = _rbMago.Checked
            ? new Mago(nombre)
            : _rbArquero.Checked
                ? new Arquero(nombre)
                : new Guerrero(nombre);

        IniciarPartidaConHeroe(heroe);
    }

    private void CrearPorComando()
    {
        ResultadoComandoHeroe res = CreadorHeroePorComando.CrearDesdeComando(_txtComando.Text);
        if (!res.Exito || res.Heroe is null)
        {
            MessageBox.Show(res.Mensaje, "Crear Personaje por Comando", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        IniciarPartidaConHeroe(res.Heroe);
    }

    private void IniciarPartidaConHeroe(Personaje heroe)
    {
        CreadorHeroePorComando.EquiparEquipoInicial(heroe);

        long nuevoId = _repositorio.GuardarPartida(null, heroe, salaActual: 1, enemigosDerrotados: 0);
        PartidaSeleccionada = new PartidaCargada(nuevoId, heroe, SalaActual: 1, EnemigosDerrotados: 0);
        DialogResult = DialogResult.OK;
        Close();
    }
}
