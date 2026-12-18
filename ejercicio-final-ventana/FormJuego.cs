using RpgConsola.Data;
using RpgConsola.Engine;
using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;
using RpgConsola.UI;

namespace RpgVentana;

/// <summary>
/// Ventana principal del RPG en modo gráfico: estado, visor pixel art monocromo, combate, inventario y SQLite.
/// </summary>
public class FormJuego : Form
{
    private readonly RepositorioPartidas _repositorio;
    private readonly long _partidaId;
    private readonly Personaje _heroe;
    private int _salaActual;
    private int _enemigosDerrotados;
    private Enemigo? _enemigoActual;

    // UI superior y estado
    private readonly Label _lblTituloSala;
    private readonly Label _lblStats;
    private readonly ProgressBar _pbVidaHeroe;
    private readonly ProgressBar _pbManaHeroe;
    private readonly ProgressBar _pbExpHeroe;
    private readonly Label _lblMana;
    private readonly Label _lblExpDetalle;
    private readonly Label _lblEnemigoInfo;
    private readonly ProgressBar _pbVidaEnemigo;

    // Visor pixel art monocromo + animación por Timer
    private readonly Label _lblVisorArena;
    private readonly CheckBox _chkAnimaciones;
    private readonly Button _btnConfigAudio;
    private readonly System.Windows.Forms.Timer _timerAnimacion;
    private List<string[]>? _framesPendientes;
    private List<string[]>? _ultimosFrames;
    private string _tituloUltimaAnimacion = "Arena";
    private int _indiceFrame;

    // Bitácora y controles de acción
    private readonly TextBox _txtBitacora;
    private readonly Button _btnExplorar;
    private readonly Button _btnTienda;
    private readonly Button _btnDescansar;
    private readonly Button _btnGuardarSalir;
    private readonly Button _btnAtacar;
    private readonly Button _btnHabilidad;
    private readonly Button _btnPocionCombate;
    private readonly Button _btnHuir;
    private readonly Button _btnRetosEnVivo;
    private readonly Button _btnRepetirAnim;

    // Inventario lateral
    private readonly ListBox _lstInventario;
    private readonly Label _lblValorInventario;
    private readonly Button _btnEquiparArma;
    private readonly Button _btnEquiparArmadura;
    private readonly Button _btnUsarPocion;

    public FormJuego(RepositorioPartidas repositorio, PartidaCargada partida)
    {
        _repositorio = repositorio;
        _partidaId = partida.Id;
        _heroe = partida.Heroe;
        _salaActual = partida.SalaActual;
        _enemigosDerrotados = partida.EnemigosDerrotados;

        Text = $"⚔️ Las Crónicas de C# — {_heroe.Nombre} ({_heroe.ClaseHeroe})";
        ClientSize = new Size(940, 620);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(18, 20, 28);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        _timerAnimacion = new System.Windows.Forms.Timer { Interval = 95 };
        _timerAnimacion.Tick += TimerAnimacion_Tick;

        // Encabezado de estado
        _lblTituloSala = new Label
        {
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(16, 12, 600, 26)
        };

        _lblStats = new Label
        {
            ForeColor = Color.FromArgb(200, 210, 228),
            Bounds = new Rectangle(16, 40, 600, 22)
        };

        var lblHpTexto = new Label { Text = "HP:", Bounds = new Rectangle(16, 66, 36, 18) };
        _pbVidaHeroe = new ProgressBar { Bounds = new Rectangle(54, 66, 230, 18) };

        _lblMana = new Label { Text = "Maná:", Bounds = new Rectangle(310, 66, 48, 18) };
        _pbManaHeroe = new ProgressBar { Bounds = new Rectangle(362, 66, 254, 18) };

        var lblExpTexto = new Label { Text = "EXP:", ForeColor = Color.FromArgb(145, 215, 255), Bounds = new Rectangle(16, 88, 36, 18) };
        _pbExpHeroe = new ProgressBar { Bounds = new Rectangle(54, 88, 430, 18) };
        _lblExpDetalle = new Label
        {
            ForeColor = Color.FromArgb(145, 215, 255),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
            Bounds = new Rectangle(490, 88, 126, 18)
        };

        _lblEnemigoInfo = new Label
        {
            ForeColor = Color.FromArgb(255, 155, 145),
            Bounds = new Rectangle(16, 112, 340, 18)
        };
        _pbVidaEnemigo = new ProgressBar { Bounds = new Rectangle(360, 112, 256, 18) };

        // Visor gráfico monocromo
        _lblVisorArena = new Label
        {
            BackColor = Color.FromArgb(10, 12, 16),
            ForeColor = Color.FromArgb(228, 232, 240),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 11f),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(16, 136, 600, 170)
        };

        // Botonera de exploración y combate
        _btnExplorar = CrearBoton("⚔️ Explorar Sala", Color.FromArgb(46, 118, 210), new Rectangle(16, 314, 145, 36));
        _btnExplorar.Click += (_, _) => IniciarCombate();

        _btnTienda = CrearBoton("🏪 Tienda / Forja", Color.FromArgb(48, 56, 76), new Rectangle(168, 314, 145, 36));
        _btnTienda.Click += (_, _) => AbrirTienda();

        _btnDescansar = CrearBoton("🏕️ Hoguera (10g)", Color.FromArgb(48, 56, 76), new Rectangle(320, 314, 145, 36));
        _btnDescansar.Click += (_, _) => Descansar();

        _btnGuardarSalir = CrearBoton("💾 Guardar y Salir", Color.FromArgb(46, 130, 82), new Rectangle(472, 314, 144, 36));
        _btnGuardarSalir.Click += (_, _) =>
        {
            GuardarProgreso();
            Close();
        };

        _btnAtacar = CrearBoton("🗡️ Ataque Básico", Color.FromArgb(165, 62, 58), new Rectangle(16, 356, 145, 36));
        _btnAtacar.Click += (_, _) => EjecutarAccionCombate("1");

        _btnHabilidad = CrearBoton("✨ Habilidad", Color.FromArgb(148, 82, 38), new Rectangle(168, 356, 145, 36));
        _btnHabilidad.Click += (_, _) => EjecutarAccionCombate("2");

        _btnPocionCombate = CrearBoton("🧪 Usar Poción", Color.FromArgb(46, 130, 82), new Rectangle(320, 356, 145, 36));
        _btnPocionCombate.Click += (_, _) => EjecutarAccionCombate("3");

        _btnHuir = CrearBoton("🏃 Huir", Color.FromArgb(65, 70, 85), new Rectangle(472, 356, 144, 36));
        _btnHuir.Click += (_, _) => EjecutarAccionCombate("4");

        _chkAnimaciones = new CheckBox
        {
            Text = "🎞️ Animaciones",
            Checked = true,
            ForeColor = Color.FromArgb(200, 210, 228),
            Bounds = new Rectangle(16, 398, 134, 24)
        };

        _btnConfigAudio = CrearBoton(string.Empty, Color.FromArgb(42, 48, 64), new Rectangle(154, 396, 132, 28));
        _btnConfigAudio.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        _btnConfigAudio.Click += (_, _) =>
        {
            using var conf = new FormConfiguracionAudio(Program.Musica);
            conf.ShowDialog(this);
            ActualizarTextoBotonAudio();
        };
        ActualizarTextoBotonAudio();

        _btnRetosEnVivo = CrearBoton("🧩 Retos en Vivo", Color.FromArgb(118, 72, 165), new Rectangle(292, 396, 150, 28));
        _btnRetosEnVivo.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        _btnRetosEnVivo.Click += (_, _) => AbrirTallerRetosEnVivo();

        _btnRepetirAnim = CrearBoton("🔁 Repetir anim.", Color.FromArgb(42, 48, 64), new Rectangle(448, 396, 168, 28));
        _btnRepetirAnim.Font = new Font("Segoe UI", 9f);
        _btnRepetirAnim.Click += (_, _) => RepetirUltimaAnimacion();

        // Bitácora
        _txtBitacora = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(14, 16, 22),
            ForeColor = Color.FromArgb(215, 225, 235),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5f),
            Bounds = new Rectangle(16, 430, 600, 174)
        };

        // Inventario lateral derecho
        var grpInv = new GroupBox
        {
            Text = "🎒 Inventario",
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(632, 12, 292, 592)
        };

        _lblValorInventario = new Label
        {
            ForeColor = Color.FromArgb(180, 195, 215),
            Bounds = new Rectangle(12, 26, 268, 22)
        };

        _lstInventario = new ListBox
        {
            BackColor = Color.FromArgb(26, 30, 42),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(12, 52, 268, 392)
        };

        _btnEquiparArma = CrearBoton("🗡️ Equipar Mejor Arma", Color.FromArgb(48, 56, 76), new Rectangle(12, 454, 268, 38));
        _btnEquiparArma.Click += (_, _) => EquiparMejorArma();

        _btnEquiparArmadura = CrearBoton("🛡️ Equipar Mejor Armadura", Color.FromArgb(48, 56, 76), new Rectangle(12, 498, 268, 38));
        _btnEquiparArmadura.Click += (_, _) => EquiparMejorArmadura();

        _btnUsarPocion = CrearBoton("🧪 Usar Poción Seleccionada", Color.FromArgb(46, 130, 82), new Rectangle(12, 542, 268, 38));
        _btnUsarPocion.Click += (_, _) => UsarPocionDesdeInventario();

        grpInv.Controls.AddRange(new Control[]
        {
            _lblValorInventario, _lstInventario, _btnEquiparArma, _btnEquiparArmadura, _btnUsarPocion
        });

        Controls.AddRange(new Control[]
        {
            _lblTituloSala, _lblStats, lblHpTexto, _pbVidaHeroe, _lblMana, _pbManaHeroe,
            lblExpTexto, _pbExpHeroe, _lblExpDetalle,
            _lblEnemigoInfo, _pbVidaEnemigo, _lblVisorArena,
            _btnExplorar, _btnTienda, _btnDescansar, _btnGuardarSalir,
            _btnAtacar, _btnHabilidad, _btnPocionCombate, _btnHuir,
            _chkAnimaciones, _btnConfigAudio, _btnRetosEnVivo, _btnRepetirAnim, _txtBitacora, grpInv
        });

        RegistrarBitacora($"✅ Aventura iniciada con {_heroe.Nombre} ({_heroe.ClaseHeroe} Nv.{_heroe.Nivel}) en la Sala {_salaActual}.");
        ActualizarVista();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _timerAnimacion.Stop();
        _timerAnimacion.Dispose();
        base.OnFormClosing(e);
    }

    private static Button CrearBoton(string texto, Color fondo, Rectangle bounds)
    {
        return new Button
        {
            Text = texto,
            BackColor = fondo,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Bounds = bounds
        };
    }

    private void ActualizarVista()
    {
        _lblTituloSala.Text = $"🏰 SALA {_salaActual} | Victorias: {_enemigosDerrotados} | XP: {_heroe.Experiencia}/{_heroe.ExperienciaParaSiguienteNivel} | 🪙 Oro: {_heroe.Oro}";
        string arma = _heroe.ArmaEquipada?.Nombre ?? "Sin arma";
        string armadura = _heroe.ArmaduraEquipada is not null
            ? $"{_heroe.ArmaduraEquipada.Nombre} (-{_heroe.ArmaduraEquipada.PorcentajeEntero}%)"
            : "Sin armadura";
        _lblStats.Text = $"Nv.{_heroe.Nivel} | ATK: {_heroe.AtaqueTotal} ({arma}) | DEF: {armadura}";

        _pbVidaHeroe.Maximum = Math.Max(1, _heroe.VidaMaxima);
        _pbVidaHeroe.Value = Math.Clamp(_heroe.Vida, 0, _pbVidaHeroe.Maximum);

        int expMax = Math.Max(1, _heroe.ExperienciaParaSiguienteNivel);
        int expActual = Math.Clamp(_heroe.Experiencia, 0, expMax);
        _pbExpHeroe.Maximum = expMax;
        _pbExpHeroe.Value = expActual;
        int pctExp = (int)Math.Round(expActual * 100.0 / expMax);
        _lblExpDetalle.Text = $"{_heroe.Experiencia}/{_heroe.ExperienciaParaSiguienteNivel} ({pctExp}%)";

        bool esMago = _heroe is Mago;
        bool esGuerrero = _heroe is Guerrero;
        _lblMana.Visible = esMago || esGuerrero;
        _pbManaHeroe.Visible = esMago || esGuerrero;
        if (_heroe is Mago mago)
        {
            _lblMana.Text = "Maná:";
            _lblMana.ForeColor = Color.FromArgb(145, 215, 255);
            _pbManaHeroe.Maximum = Math.Max(1, mago.ManaMaximo);
            _pbManaHeroe.Value = Math.Clamp(mago.Mana, 0, _pbManaHeroe.Maximum);
        }
        else if (_heroe is Guerrero guerrero)
        {
            _lblMana.Text = $"Energía ({guerrero.Energia}/{guerrero.EnergiaMaxima}):";
            _lblMana.ForeColor = Color.FromArgb(245, 200, 95);
            _lblMana.Bounds = new Rectangle(304, 66, 118, 18);
            _pbManaHeroe.Bounds = new Rectangle(424, 66, 192, 18);
            _pbManaHeroe.Maximum = Math.Max(1, guerrero.EnergiaMaxima);
            _pbManaHeroe.Value = Math.Clamp(guerrero.Energia, 0, _pbManaHeroe.Maximum);
        }

        bool enCombate = _enemigoActual is not null && _enemigoActual.EstaVivo;
        _lblEnemigoInfo.Visible = enCombate;
        _pbVidaEnemigo.Visible = enCombate;
        if (_enemigoActual is not null && enCombate)
        {
            _lblEnemigoInfo.Text = $"👹 {_enemigoActual.Nombre} [HP: {_enemigoActual.Vida}/{_enemigoActual.VidaMaxima} | ATK: {_enemigoActual.Ataque}]";
            _pbVidaEnemigo.Maximum = Math.Max(1, _enemigoActual.VidaMaxima);
            _pbVidaEnemigo.Value = Math.Clamp(_enemigoActual.Vida, 0, _pbVidaEnemigo.Maximum);
        }

        _btnExplorar.Enabled = !enCombate && _heroe.EstaVivo;
        _btnTienda.Enabled = !enCombate && _heroe.EstaVivo;
        _btnDescansar.Enabled = !enCombate && _heroe.EstaVivo;

        _btnAtacar.Enabled = enCombate;
        _btnHabilidad.Enabled = enCombate;
        _btnPocionCombate.Enabled = enCombate;
        _btnHuir.Enabled = enCombate;
        _btnHabilidad.Text = _heroe is Mago
            ? "🔥 Bola de Fuego"
            : _heroe is Arquero
                ? "🎯 Flecha Precisa"
                : _heroe is Guerrero
                    ? "⚔️ Golpe Devastador"
                    : $"✨ {_heroe.NombreHabilidadEspecial.Split('(')[0].Trim()}";

        _btnRepetirAnim.Enabled = _chkAnimaciones.Checked && _ultimosFrames is not null;

        _lblValorInventario.Text = $"Objetos ({_heroe.Inventario.Cantidad}/{_heroe.Inventario.CapacidadMaxima}) | Valor: {_heroe.Inventario.ValorTotal()} oro";
        _lstInventario.Items.Clear();
        foreach (Item item in _heroe.Inventario.Objetos)
            _lstInventario.Items.Add(item.ToString());

        if (!_timerAnimacion.Enabled)
        {
            if (enCombate && _enemigoActual is not null)
                MostrarCuadroEnVisor(AnimadorConsola.ConstruirCuadroReposo(_heroe, _enemigoActual), $"{_heroe.Nombre} vs {_enemigoActual.Nombre}");
            else
                MostrarCuadroEnVisor(AnimadorConsola.ConstruirCuadroSoloHeroe(_heroe), $"{_heroe.Nombre} — Explorando Sala {_salaActual}");
        }
    }

    private void IniciarCombate()
    {
        _enemigoActual = FabricaEnemigos.CrearParaSala(_salaActual);
        RegistrarBitacora($"\r\n⚔️ ¡Un {_enemigoActual.Nombre} bloquea tu camino! (HP: {_enemigoActual.Vida}, ATK: {_enemigoActual.Ataque})");
        ActualizarVista();
    }

    private void EjecutarAccionCombate(string accion)
    {
        if (_enemigoActual is null || !_heroe.EstaVivo)
            return;

        switch (accion)
        {
            case "1":
                int danio = _heroe.Atacar(_enemigoActual);
                RegistrarBitacora($"🗡️ {_heroe.Nombre} golpea a {_enemigoActual.Nombre} causando {danio} de daño.");
                ReproducirAnimacion(AnimadorConsola.ConstruirFramesAtaqueHeroe(_heroe, _enemigoActual, false), $"{_heroe.Nombre} -> {_enemigoActual.Nombre}");
                break;

            case "2":
                var (msg, danioHab) = _heroe.UsarHabilidadEspecial(_enemigoActual);
                RegistrarBitacora($"{msg} (Daño: {danioHab})");
                ReproducirAnimacion(AnimadorConsola.ConstruirFramesAtaqueHeroe(_heroe, _enemigoActual, true), $"{_heroe.Nombre} -> {_enemigoActual.Nombre}");
                break;

            case "3":
                var pocion = _heroe.Inventario.Objetos.OfType<IUsable>().FirstOrDefault();
                if (pocion is null)
                {
                    RegistrarBitacora("🎒 No tienes pociones disponibles en el inventario.");
                    return;
                }
                RegistrarBitacora(pocion.Usar(_heroe));
                if (pocion is Item itemPocion)
                    _heroe.Inventario.Quitar(itemPocion);
                break;

            case "4":
                RegistrarBitacora($"🏃 {_heroe.Nombre} escapa tácticamente de la sala.");
                _enemigoActual = null;
                ActualizarVista();
                return;
        }

        if (!_enemigoActual.EstaVivo)
        {
            Enemigo derrotado = _enemigoActual;
            _enemigoActual = null;
            _enemigosDerrotados++;

            RegistrarBitacora($"🎉 ¡Has derrotado a {derrotado.Nombre}! (+{derrotado.RecompensaOro} oro, +{derrotado.RecompensaXp} XP)");
            _heroe.GanarOro(derrotado.RecompensaOro);
            if (_heroe.GanarExperiencia(derrotado.RecompensaXp))
                RegistrarBitacora($"⭐ ¡{_heroe.Nombre} subió a Nivel {_heroe.Nivel}! (HP: {_heroe.Vida}/{_heroe.VidaMaxima}, ATK: {_heroe.AtaqueTotal})");

            if (_enemigosDerrotados == 1)
                RegistrarBitacora($"🏆 [LOGRO] Primera Sangre: {_heroe.Nombre} venció a {derrotado.Nombre}.");
            else if (_enemigosDerrotados == 3)
                RegistrarBitacora("🏆 [LOGRO] Veterano de la Mazmorra (3 victorias).");
            if (derrotado.Nombre.Contains("Dragón"))
                RegistrarBitacora($"🏆 [LOGRO] Matadragones: ¡{_heroe.Nombre} es una leyenda!");

            Item botin = FabricaEnemigos.GenerarBotin(_salaActual);
            if (_heroe.Inventario.Agregar(botin))
                RegistrarBitacora($"🎁 Botín encontrado: {botin}");
            else
                RegistrarBitacora($"⚠️ Inventario lleno; dejas atrás {botin}");

            _salaActual++;
            ReproducirAnimacion(AnimadorConsola.ConstruirFramesVictoria(_heroe, derrotado), $"VICTORIA: {_heroe.Nombre}");
            GuardarProgreso();
            ActualizarVista();
            return;
        }

        string turnoEnemigo = _enemigoActual.DecidirTurno(_heroe);
        RegistrarBitacora(turnoEnemigo);

        if (_heroe is Mago mago && _heroe.EstaVivo)
            mago.RegenerarMana(5);
        else if (_heroe is Guerrero guerrero && _heroe.EstaVivo)
            guerrero.RegenerarEnergia(8);

        if (!_heroe.EstaVivo)
        {
            RegistrarBitacora($"💀 {_heroe.Nombre} ha caído en combate... Tu último guardado previo sigue disponible.");
            _enemigoActual = null;
            ActualizarVista();
            MessageBox.Show(
                $"{_heroe.Nombre} cayó en la Sala {_salaActual}. Puedes volver a abrir tu último guardado en SQLite.",
                "Fin del combate",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        ActualizarVista();
    }

    private void AbrirTienda()
    {
        using var tienda = new FormTienda(_heroe);
        tienda.ShowDialog(this);
        if (tienda.HuboCambios)
        {
            GuardarProgreso();
            ActualizarVista();
        }
    }

    private void Descansar()
    {
        const int costo = 10;
        if (!_heroe.GastarOro(costo))
        {
            RegistrarBitacora($"❌ Necesitas {costo} de oro para descansar en la hoguera.");
            return;
        }

        int curado = _heroe.Curar(_heroe.VidaMaxima / 2);
        RegistrarBitacora($"🏕️ Descansas en la hoguera y recuperas {curado} HP.");
        if (_heroe is Mago mago)
        {
            mago.RegenerarMana(mago.ManaMaximo);
            RegistrarBitacora($"✨ Maná restaurado por completo ({mago.Mana}/{mago.ManaMaximo}).");
        }
        else if (_heroe is Guerrero guerrero)
        {
            guerrero.RegenerarEnergia(guerrero.EnergiaMaxima);
            RegistrarBitacora($"⚡ Energía restaurada por completo ({guerrero.Energia}/{guerrero.EnergiaMaxima}).");
        }

        GuardarProgreso();
        ActualizarVista();
    }

    private void EquiparMejorArma()
    {
        Arma? mejorArma = _heroe.Inventario.Objetos
            .OfType<Arma>()
            .OrderByDescending(a => a.DanioExtra)
            .FirstOrDefault();

        if (mejorArma is null)
        {
            RegistrarBitacora("ℹ️ No tienes armas guardadas en tu inventario.");
            return;
        }

        _heroe.Inventario.Quitar(mejorArma);
        if (_heroe.ArmaEquipada is not null)
            _heroe.Inventario.Agregar(_heroe.ArmaEquipada);

        _heroe.EquiparArma(mejorArma);
        RegistrarBitacora($"🗡️ Equipaste: {mejorArma}");
        GuardarProgreso();
        ActualizarVista();
    }

    private void EquiparMejorArmadura()
    {
        Armadura? mejorArmadura = _heroe.Inventario.Objetos
            .OfType<Armadura>()
            .OrderByDescending(a => a.ReduccionPorcentaje)
            .FirstOrDefault();

        if (mejorArmadura is null)
        {
            RegistrarBitacora("ℹ️ No tienes armaduras guardadas en tu inventario.");
            return;
        }

        _heroe.Inventario.Quitar(mejorArmadura);
        if (_heroe.ArmaduraEquipada is not null)
            _heroe.Inventario.Agregar(_heroe.ArmaduraEquipada);

        _heroe.EquiparArmadura(mejorArmadura);
        RegistrarBitacora($"🛡️ Equipaste: {mejorArmadura}");
        GuardarProgreso();
        ActualizarVista();
    }

    private void UsarPocionDesdeInventario()
    {
        int idx = _lstInventario.SelectedIndex;
        Item? seleccionado = idx >= 0 && idx < _heroe.Inventario.Objetos.Count
            ? _heroe.Inventario.Objetos[idx]
            : _heroe.Inventario.Objetos.OfType<Item>().FirstOrDefault(i => i is IUsable);

        if (seleccionado is not IUsable usable)
        {
            RegistrarBitacora("ℹ️ Selecciona una poción (objeto usable) del inventario.");
            return;
        }

        RegistrarBitacora(usable.Usar(_heroe));
        _heroe.Inventario.Quitar(seleccionado);
        GuardarProgreso();
        ActualizarVista();
    }

    private void ReproducirAnimacion(List<string[]> frames, string titulo, bool guardarHistorial = true)
    {
        if (guardarHistorial)
        {
            _ultimosFrames = frames;
            _tituloUltimaAnimacion = titulo;
        }

        if (!_chkAnimaciones.Checked || frames.Count == 0)
            return;

        _timerAnimacion.Stop();
        _framesPendientes = frames;
        _indiceFrame = 0;
        MostrarCuadroEnVisor(frames[0], titulo);
        _timerAnimacion.Start();
    }

    private void RepetirUltimaAnimacion()
    {
        if (_ultimosFrames is null)
            return;

        ReproducirAnimacion(_ultimosFrames, $"{_tituloUltimaAnimacion} (Repetición)", guardarHistorial: false);
    }

    private void TimerAnimacion_Tick(object? sender, EventArgs e)
    {
        if (_framesPendientes is null)
        {
            _timerAnimacion.Stop();
            return;
        }

        _indiceFrame++;
        if (_indiceFrame >= _framesPendientes.Count)
        {
            _timerAnimacion.Stop();
            _framesPendientes = null;
            ActualizarVista();
            return;
        }

        MostrarCuadroEnVisor(_framesPendientes[_indiceFrame], _tituloUltimaAnimacion);
    }

    private void MostrarCuadroEnVisor(string[] cuadro, string titulo)
    {
        _lblVisorArena.Text = $"[ {titulo} ]\n\n" + string.Join("\n", cuadro);
    }

    private void ActualizarTextoBotonAudio()
    {
        _btnConfigAudio.Text = Program.Musica.EstaReproduciendo
            ? $"⚙️ Audio ({Program.Musica.NivelVolumen}/10)"
            : "⚙️ Audio (OFF)";
    }

    private void GuardarProgreso()
    {
        if (_heroe.EstaVivo)
            _repositorio.GuardarPartida(_partidaId, _heroe, _salaActual, _enemigosDerrotados);
    }

    private void AbrirTallerRetosEnVivo()
    {
        string? raiz = ServicioRetosEnVivo.EncontrarRaizSolucion();
        GuardarProgreso();
        using var taller = new FormTallerRetos(_repositorio, _partidaId, _heroe, raiz);
        taller.ShowDialog(this);
        ActualizarVista();
    }

    private void RegistrarBitacora(string mensaje)
    {
        _txtBitacora.AppendText(mensaje + Environment.NewLine);
    }
}
