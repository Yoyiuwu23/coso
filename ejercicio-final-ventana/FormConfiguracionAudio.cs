using RpgConsola.Audio;

namespace RpgVentana;

/// <summary>
/// Ventana modal de configuración de audio 8-bit con interruptor y selector desplegable (1 a 10).
/// Los cambios de volumen se aplican al instante sin reiniciar la música.
/// </summary>
public sealed class FormConfiguracionAudio : Form
{
    private readonly ReproductorMusica8Bits _reproductor;
    private readonly CheckBox _chkMusicaActiva;
    private readonly ComboBox _cmbVolumen;
    private readonly Label _lblEstado;
    private bool _inicializando = true;

    public FormConfiguracionAudio(ReproductorMusica8Bits reproductor)
    {
        _reproductor = reproductor;

        Text = "⚙️ Configuración de Audio";
        ClientSize = new Size(390, 226);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(20, 22, 30);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        var lblTitulo = new Label
        {
            Text = "🎵 Audio Chiptune 8-Bits (Sin Copyright)",
            ForeColor = Color.FromArgb(245, 198, 92),
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Bounds = new Rectangle(18, 16, 354, 24)
        };

        _chkMusicaActiva = new CheckBox
        {
            Text = "🔊 Música de fondo activada",
            Checked = _reproductor.EstaReproduciendo,
            ForeColor = Color.White,
            Bounds = new Rectangle(18, 52, 354, 26)
        };
        _chkMusicaActiva.CheckedChanged += (_, _) =>
        {
            if (_inicializando) return;
            if (_chkMusicaActiva.Checked) _reproductor.IniciarBucle();
            else _reproductor.Detener();
            ActualizarTextoEstado();
        };

        var lblVol = new Label
        {
            Text = "Nivel de volumen (1 a 10):",
            ForeColor = Color.FromArgb(200, 210, 228),
            Bounds = new Rectangle(18, 90, 220, 22)
        };

        _cmbVolumen = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Bounds = new Rectangle(18, 116, 354, 28)
        };

        for (int nivel = 1; nivel <= 10; nivel++)
        {
            string etiqueta = nivel switch
            {
                1 => "1 — Susurro (10%)",
                3 => "3 — Suave (30%)",
                5 => "5 — Medio recomendado (50%)",
                8 => "8 — Alto (80%)",
                10 => "10 — Máximo (100%)",
                _ => $"{nivel} — ({nivel * 10}%)"
            };
            _cmbVolumen.Items.Add(etiqueta);
        }

        _cmbVolumen.SelectedIndex = Math.Clamp(_reproductor.NivelVolumen, 1, 10) - 1;
        _cmbVolumen.SelectedIndexChanged += (_, _) =>
        {
            if (_inicializando || _cmbVolumen.SelectedIndex < 0) return;
            _reproductor.EstablecerVolumen(_cmbVolumen.SelectedIndex + 1);
            ActualizarTextoEstado();
        };

        _lblEstado = new Label
        {
            ForeColor = Color.FromArgb(130, 210, 160),
            Font = new Font("Segoe UI", 9f),
            Bounds = new Rectangle(18, 152, 354, 22)
        };

        var btnCerrar = new Button
        {
            Text = "Aceptar",
            BackColor = Color.FromArgb(46, 118, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Bounds = new Rectangle(252, 180, 120, 34)
        };
        btnCerrar.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            lblTitulo, _chkMusicaActiva, lblVol, _cmbVolumen, _lblEstado, btnCerrar
        });

        _inicializando = false;
        ActualizarTextoEstado();
    }

    private void ActualizarTextoEstado()
    {
        _lblEstado.Text = _reproductor.EstaReproduciendo
            ? $"Estado: 🔊 Reproduciendo a volumen {_reproductor.NivelVolumen}/10 (continuo)"
            : $"Estado: 🔇 Silenciada (volumen guardado: {_reproductor.NivelVolumen}/10)";
    }
}
