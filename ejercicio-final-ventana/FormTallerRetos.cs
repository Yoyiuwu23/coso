using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Models;

namespace RpgVentana;

/// <summary>
/// Taller interactivo por personaje: compila en memoria con Roslyn,
/// guarda el código del reto en SQLite solo para esta partida y lo activa en vivo sin reiniciar.
/// </summary>
public sealed class FormTallerRetos : Form
{
    private readonly RepositorioPartidas _repositorio;
    private readonly long _partidaId;
    private readonly Personaje _heroe;
    private readonly string? _raizSolucion;
    private readonly IReadOnlyList<DefinicionRetoVivo> _catalogo;
    private Dictionary<string, RetoGuardadoPersonaje> _retosGuardados;

    private readonly ListBox _lstRetos;
    private readonly Label _lblTituloReto;
    private readonly Label _lblDescripcion;
    private readonly TextBox _txtCodigo;
    private readonly TextBox _txtSalida;
    private readonly Button _btnProbarYGuardar;
    private readonly Button _btnPlantillaBase;
    private readonly Button _btnReiniciarPj;

    public FormTallerRetos(RepositorioPartidas repositorio, long partidaId, Personaje heroe, string? raizSolucion)
    {
        _repositorio = repositorio;
        _partidaId = partidaId;
        _heroe = heroe;
        _raizSolucion = raizSolucion;
        _catalogo = ServicioRetosEnVivo.ObtenerCatalogo();
        _retosGuardados = _repositorio.ObtenerRetosPersonaje(_partidaId);

        Text = $"🧩 Retos en Vivo — {_heroe.Nombre} ({_heroe.ClaseHeroe})";
        ClientSize = new Size(920, 610);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(18, 20, 28);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        var lblBanner = new Label
        {
            Text = $"Solo para {_heroe.Nombre} (Partida #{_partidaId}): se compila en vivo en memoria y se guarda en SQLite sin afectar a otros personajes.",
            ForeColor = Color.FromArgb(130, 210, 160),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(16, 12, 888, 24)
        };

        _lstRetos = new ListBox
        {
            BackColor = Color.FromArgb(26, 30, 42),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(16, 44, 300, 358)
        };
        _lstRetos.SelectedIndexChanged += (_, _) => CargarRetoSeleccionado();

        _btnReiniciarPj = CrearBoton("🧹 Reiniciar Retos de este PJ", Color.FromArgb(130, 52, 58), new Rectangle(16, 410, 300, 34));
        _btnReiniciarPj.Click += (_, _) => ReiniciarRetosPersonaje();

        _lblTituloReto = new Label
        {
            ForeColor = Color.FromArgb(245, 198, 92),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Bounds = new Rectangle(332, 42, 572, 24)
        };

        _lblDescripcion = new Label
        {
            ForeColor = Color.FromArgb(200, 210, 228),
            Bounds = new Rectangle(332, 68, 572, 36)
        };

        _txtCodigo = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            AcceptsTab = true,
            AcceptsReturn = true,
            WordWrap = false,
            BackColor = Color.FromArgb(12, 14, 20),
            ForeColor = Color.FromArgb(228, 236, 248),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 10f),
            Bounds = new Rectangle(332, 108, 572, 294)
        };

        _btnPlantillaBase = CrearBoton("↩️ Ver Plantilla TODO", Color.FromArgb(48, 56, 76), new Rectangle(332, 410, 180, 34));
        _btnPlantillaBase.Click += (_, _) => CargarPlantillaOriginal();

        _btnProbarYGuardar = CrearBoton("⚡ Compilar, Probar y Activar en Vivo", Color.FromArgb(46, 130, 82), new Rectangle(520, 410, 384, 34));
        _btnProbarYGuardar.Click += (_, _) => ProbarYActivarEnVivo();

        _txtSalida = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(14, 16, 22),
            ForeColor = Color.FromArgb(205, 215, 228),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9f),
            Bounds = new Rectangle(16, 454, 888, 106)
        };

        var btnCerrar = CrearBoton("Volver al Juego (ya activo)", Color.FromArgb(46, 118, 210), new Rectangle(684, 568, 220, 32));
        btnCerrar.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            lblBanner, _lstRetos, _btnReiniciarPj, _lblTituloReto, _lblDescripcion,
            _txtCodigo, _btnPlantillaBase, _btnProbarYGuardar, _txtSalida, btnCerrar
        });

        PoblarListaRetos();
        if (_lstRetos.Items.Count > 0)
            _lstRetos.SelectedIndex = 0;
    }

    private DefinicionRetoVivo? RetoActual
        => _lstRetos.SelectedIndex >= 0 && _lstRetos.SelectedIndex < _catalogo.Count
            ? _catalogo[_lstRetos.SelectedIndex]
            : null;

    private void PoblarListaRetos()
    {
        int seleccionado = _lstRetos.SelectedIndex;
        _lstRetos.Items.Clear();

        foreach (DefinicionRetoVivo r in _catalogo)
        {
            string icono = _heroe.RetosActivos.RetosActivosIds.Contains(r.Id) ? "✅" : "⏳";
            _lstRetos.Items.Add($"{icono} {r.Titulo}");
        }

        if (seleccionado >= 0 && seleccionado < _lstRetos.Items.Count)
            _lstRetos.SelectedIndex = seleccionado;
    }

    private void CargarRetoSeleccionado()
    {
        DefinicionRetoVivo? reto = RetoActual;
        if (reto is null)
            return;

        bool activo = _heroe.RetosActivos.RetosActivosIds.Contains(reto.Id);
        _lblTituloReto.Text = $"{reto.Titulo}  |  Estado en {_heroe.Nombre}: {(activo ? "✅ Desbloqueado" : "⏳ Pendiente")}";
        _lblDescripcion.Text = $"Objetivo: {reto.Descripcion}";

        if (_retosGuardados.TryGetValue(reto.Id, out RetoGuardadoPersonaje? guardado) &&
            guardado.Completado &&
            !string.IsNullOrWhiteSpace(guardado.CodigoCSharp))
        {
            _txtCodigo.Text = guardado.CodigoCSharp;
            _txtSalida.Text = $"✅ Cargado tu código guardado ({guardado.ActualizadoEn}) para {_heroe.Nombre}.";
            return;
        }

        CargarPlantillaOriginal();
        _txtSalida.Text = $"⏳ Reto pendiente para {_heroe.Nombre}. Completa el método y pulsa 'Compilar, Probar y Activar en Vivo'.";
    }

    private void CargarPlantillaOriginal()
    {
        DefinicionRetoVivo? reto = RetoActual;
        if (reto is null)
            return;

        if (_raizSolucion is not null)
        {
            try
            {
                _txtCodigo.Text = ServicioRetosEnVivo.ExtraerBloqueEditable(_raizSolucion, reto);
                return;
            }
            catch
            {
                // Continúa con plantilla de respaldo
            }
        }

        _txtCodigo.Text = $"// Escribe aquí tu implementación para {reto.Titulo}";
    }

    private void ProbarYActivarEnVivo()
    {
        DefinicionRetoVivo? reto = RetoActual;
        if (reto is null)
            return;

        _btnProbarYGuardar.Enabled = false;
        try
        {
            ResultadoValidacionReto res = CompiladorRetosRoslyn.CompilarProbarYActivar(_heroe, reto.Id, _txtCodigo.Text);
            if (!res.Compilo)
            {
                _txtSalida.Text = "❌ ERROR DE COMPILACIÓN (nada se guardó en este personaje):\r\n" + res.Salida;
                return;
            }

            if (!res.TestSuperado)
            {
                _txtSalida.Text = "⚠️ Compiló, pero aún NO cumple la regla del reto (no se guardó):\r\n" + res.Salida;
                return;
            }

            _repositorio.GuardarRetoPersonaje(_partidaId, reto.Id, _txtCodigo.Text, completado: true);
            _retosGuardados = _repositorio.ObtenerRetosPersonaje(_partidaId);
            PoblarListaRetos();
            _lblTituloReto.Text = $"{reto.Titulo}  |  Estado en {_heroe.Nombre}: ✅ Desbloqueado";
            _txtSalida.Text = $"🎉 {res.Salida}\r\n💾 Guardado en SQLite solo para {_heroe.Nombre}. ¡Ya puedes volver y usarlo sin reiniciar!";
        }
        finally
        {
            _btnProbarYGuardar.Enabled = true;
        }
    }

    private void ReiniciarRetosPersonaje()
    {
        DialogResult confirm = MessageBox.Show(
            $"¿Seguro que quieres borrar los retos desbloqueados de {_heroe.Nombre}?\nVolverá a empezar en 0/{_catalogo.Count} (su nivel, oro e inventario no se tocan).",
            "Reiniciar Retos del Personaje",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        _repositorio.LimpiarRetosPersonaje(_partidaId);
        _heroe.ReiniciarRetosPersonalizados();
        _retosGuardados = _repositorio.ObtenerRetosPersonaje(_partidaId);

        PoblarListaRetos();
        CargarRetoSeleccionado();
        _txtSalida.Text = $"🧹 Retos de {_heroe.Nombre} reiniciados a 0/{_catalogo.Count}.";
    }

    private static Button CrearBoton(string texto, Color fondo, Rectangle bounds) => new()
    {
        Text = texto,
        BackColor = fondo,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        Cursor = Cursors.Hand,
        Bounds = bounds
    };
}
