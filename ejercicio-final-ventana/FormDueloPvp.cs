using RpgConsola.Engine;
using RpgConsola.Interfaces;
using RpgConsola.Models;
using RpgConsola.Multiplayer;
using RpgConsola.UI;

namespace RpgVentana;

/// <summary>
/// Arena gráfica 1v1 PvP en WinForms: funciona tanto en modo Local (turnos en mismo PC)
/// como en LAN WiFi (Host autoritativo / Cliente remoto).
/// </summary>
public sealed class FormDueloPvp : Form
{
    private enum ModoDuelo { Local, HostLan, ClienteLan }

    private readonly ModoDuelo _modo;
    private readonly Personaje? _j1;
    private readonly Personaje? _j2;
    private readonly MotorPvp? _motor;
    private readonly CanalLanPvp? _canal;
    private readonly CancellationTokenSource _cts = new();

    private int _turno = 1;
    private int _jugadorActivo = 1;
    private bool _dueloTerminado;

    private readonly Label _lblTurno;
    private readonly Label _lblJ1Info;
    private readonly ProgressBar _pbVidaJ1;
    private readonly ProgressBar _pbManaJ1;
    private readonly Label _lblJ2Info;
    private readonly ProgressBar _pbVidaJ2;
    private readonly ProgressBar _pbManaJ2;

    private readonly Label _lblVisorArena;
    private readonly TextBox _txtBitacora;

    private readonly Button _btnAtacar;
    private readonly Button _btnHabilidad;
    private readonly Button _btnPocion;
    private readonly Button _btnRendirse;
    private readonly Button _btnCerrar;

    private readonly System.Windows.Forms.Timer _timerAnimacion;
    private List<string[]>? _framesPendientes;
    private int _indiceFrame;
    private string _tituloAnimacion = string.Empty;
    private EstadoDueloLan _estadoActual;

    public static FormDueloPvp CrearLocal(Personaje j1, Personaje j2)
        => new(ModoDuelo.Local, j1, j2, null);

    public static FormDueloPvp CrearHostLan(Personaje j1, Personaje j2, CanalLanPvp canal)
        => new(ModoDuelo.HostLan, j1, j2, canal);

    public static FormDueloPvp CrearClienteLan(CanalLanPvp canal)
        => new(ModoDuelo.ClienteLan, null, null, canal);

    private FormDueloPvp(ModoDuelo modo, Personaje? j1, Personaje? j2, CanalLanPvp? canal)
    {
        _modo = modo;
        _j1 = j1;
        _j2 = j2;
        _canal = canal;
        if (modo != ModoDuelo.ClienteLan)
            _motor = new MotorPvp();

        Text = modo switch
        {
            ModoDuelo.Local => "⚔️ Arena 1v1 PvP — Local",
            ModoDuelo.HostLan => "⚔️ Arena 1v1 PvP — LAN Host (J1)",
            _ => "⚔️ Arena 1v1 PvP — LAN Cliente (J2)"
        };

        ClientSize = new Size(760, 560);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(18, 20, 28);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        _timerAnimacion = new System.Windows.Forms.Timer { Interval = 95 };
        _timerAnimacion.Tick += TimerAnimacion_Tick;

        _lblTurno = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(245, 198, 92),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(16, 10, 728, 30)
        };

        _lblJ1Info = new Label
        {
            AutoSize = false,
            ForeColor = Color.FromArgb(130, 210, 160),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(16, 48, 350, 38)
        };
        _pbVidaJ1 = new ProgressBar { Bounds = new Rectangle(16, 90, 350, 20) };
        _pbManaJ1 = new ProgressBar { Bounds = new Rectangle(16, 114, 350, 14), Visible = false };

        _lblJ2Info = new Label
        {
            AutoSize = false,
            ForeColor = Color.FromArgb(235, 140, 140),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(394, 48, 350, 38)
        };
        _pbVidaJ2 = new ProgressBar { Bounds = new Rectangle(394, 90, 350, 20) };
        _pbManaJ2 = new ProgressBar { Bounds = new Rectangle(394, 114, 350, 14), Visible = false };

        _lblVisorArena = new Label
        {
            BackColor = Color.FromArgb(10, 12, 16),
            ForeColor = Color.FromArgb(228, 232, 240),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(16, 138, 728, 178)
        };

        _btnAtacar = CrearBoton("⚔️ Atacar", Color.FromArgb(165, 58, 58), new Rectangle(16, 326, 160, 40));
        _btnHabilidad = CrearBoton("🔥 Habilidad", Color.FromArgb(148, 78, 38), new Rectangle(186, 326, 210, 40));
        _btnPocion = CrearBoton("🧪 Poción", Color.FromArgb(46, 130, 82), new Rectangle(406, 326, 160, 40));
        _btnRendirse = CrearBoton("🏳️ Rendirse", Color.FromArgb(80, 52, 62), new Rectangle(576, 326, 168, 40));

        _btnAtacar.Click += async (_, _) => await EnviarJugadaAsync("1");
        _btnHabilidad.Click += async (_, _) => await EnviarJugadaAsync("2");
        _btnPocion.Click += async (_, _) => await EnviarJugadaAsync("3");
        _btnRendirse.Click += async (_, _) => await EnviarJugadaAsync("4");

        _txtBitacora = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(14, 16, 22),
            ForeColor = Color.FromArgb(210, 216, 228),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5f),
            Bounds = new Rectangle(16, 376, 728, 124)
        };

        _btnCerrar = CrearBoton("🚪 Cerrar Duelo", Color.FromArgb(46, 118, 210), new Rectangle(564, 510, 180, 38));
        _btnCerrar.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            _lblTurno, _lblJ1Info, _pbVidaJ1, _pbManaJ1, _lblJ2Info, _pbVidaJ2, _pbManaJ2,
            _lblVisorArena, _btnAtacar, _btnHabilidad, _btnPocion, _btnRendirse, _txtBitacora, _btnCerrar
        });

        if (modo != ModoDuelo.ClienteLan && j1 is not null && j2 is not null)
        {
            _estadoActual = new EstadoDueloLan(
                Turno: 1,
                IndiceJugadorActivo: 1,
                CombatienteEstadoLan.DesdePersonaje(j1),
                CombatienteEstadoLan.DesdePersonaje(j2),
                $"⚔️ ¡Comienza el duelo 1v1: {j1.Nombre} vs {j2.Nombre}!",
                IndiceGanador: null,
                IndiceAtacante: null,
                EsHabilidad: false,
                FueCuracion: false);
            RegistrarBitacora(_estadoActual.UltimoEvento);
            AplicarEstado(_estadoActual);
        }
        else
        {
            var vacio = new CombatienteEstadoLan("Cargando...", "Guerrero", 1, 1, 1, 0, 0, 1, "", "", 0);
            _estadoActual = new EstadoDueloLan(1, 0, vacio, vacio, "⏳ Esperando datos del Host...", null, null, false, false);
            _lblTurno.Text = "⏳ Conectando a la sala del Host...";
            ActualizarBotones();
        }
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);

        if (_modo == ModoDuelo.HostLan && _canal is not null)
        {
            try
            {
                await _canal.EnviarAsync(new MensajeRedPvp("INICIO", Estado: _estadoActual), _cts.Token);
            }
            catch
            {
                FinalizarPorDesconexion("El cliente se desconectó al iniciar.");
            }
        }
        else if (_modo == ModoDuelo.ClienteLan && _canal is not null)
        {
            await EscucharMensajesHostAsync();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _cts.Cancel();
        _timerAnimacion.Stop();
        _timerAnimacion.Dispose();
        _canal?.Dispose();
        base.OnFormClosing(e);
    }

    private async Task EnviarJugadaAsync(string accion)
    {
        if (_dueloTerminado)
            return;

        if (_modo == ModoDuelo.ClienteLan)
        {
            if (_estadoActual.IndiceJugadorActivo != 2 || _canal is null)
                return;

            SetAccionesHabilitadas(false);
            try
            {
                await _canal.EnviarAsync(new MensajeRedPvp("ACCION", Accion: accion), _cts.Token);
            }
            catch
            {
                FinalizarPorDesconexion("Se perdió la conexión con el Host.");
            }
            return;
        }

        // Local o HostLan: ejecutar turno en MotorPvp local
        if (_modo == ModoDuelo.HostLan && _jugadorActivo != 1)
            return;

        if (_modo == ModoDuelo.HostLan)
            SetAccionesHabilitadas(false);

        await ProcesarTurnoEnHostAsync(accion);
    }

    private async Task ProcesarTurnoEnHostAsync(string? accion)
    {
        if (_j1 is null || _j2 is null || _motor is null || _dueloTerminado)
            return;

        int atacanteIdx = _jugadorActivo;
        Personaje atacante = atacanteIdx == 1 ? _j1 : _j2;
        Personaje defensor = atacanteIdx == 1 ? _j2 : _j1;

        ResultadoTurnoPvp res = _motor.EjecutarTurno(atacante, defensor, accion);
        if (!res.TurnoConsumido)
        {
            RegistrarBitacora(res.Mensaje);
            if (_modo == ModoDuelo.HostLan && atacanteIdx == 2 && _canal is not null)
            {
                var aviso = _estadoActual with { UltimoEvento = res.Mensaje, IndiceAtacante = null };
                await _canal.EnviarAsync(new MensajeRedPvp("ESTADO", Estado: aviso), _cts.Token);
            }
            return;
        }

        int? ganadorIdx = res.Ganador is null
            ? null
            : ReferenceEquals(res.Ganador, _j1) ? 1 : 2;

        if (ganadorIdx is null)
        {
            _jugadorActivo = _jugadorActivo == 1 ? 2 : 1;
            if (_jugadorActivo == 1)
                _turno++;
        }

        _estadoActual = new EstadoDueloLan(
            _turno,
            _jugadorActivo,
            CombatienteEstadoLan.DesdePersonaje(_j1),
            CombatienteEstadoLan.DesdePersonaje(_j2),
            res.Mensaje,
            ganadorIdx,
            atacanteIdx,
            res.EsHabilidad,
            res.FueCuracion);

        RegistrarBitacora(res.Mensaje);
        AplicarEstado(_estadoActual);

        if (_modo == ModoDuelo.HostLan && _canal is not null)
        {
            try
            {
                await _canal.EnviarAsync(new MensajeRedPvp(ganadorIdx is not null ? "FIN" : "ESTADO", Estado: _estadoActual), _cts.Token);
            }
            catch
            {
                FinalizarPorDesconexion("Se perdió la conexión con el rival.");
                return;
            }
        }

        if (ganadorIdx is null && _modo == ModoDuelo.HostLan && _jugadorActivo == 2)
            await EsperarJugadaClienteEnHostAsync();
    }

    private async Task EsperarJugadaClienteEnHostAsync()
    {
        if (_canal is null || _dueloTerminado)
            return;

        while (!_dueloTerminado && _jugadorActivo == 2)
        {
            MensajeRedPvp? msg;
            try
            {
                msg = await _canal.RecibirAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch
            {
                msg = null;
            }

            if (msg is null || msg.Tipo != "ACCION")
            {
                FinalizarPorDesconexion($"{_estadoActual.Jugador2.Nombre} se desconectó. ¡Gana {_estadoActual.Jugador1.Nombre}!");
                return;
            }

            await ProcesarTurnoEnHostAsync(msg.Accion);
        }
    }

    private async Task EscucharMensajesHostAsync()
    {
        if (_canal is null)
            return;

        while (!_cts.IsCancellationRequested && !_dueloTerminado)
        {
            MensajeRedPvp? msg;
            try
            {
                msg = await _canal.RecibirAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch
            {
                msg = null;
            }

            if (msg?.Estado is null)
            {
                if (!_dueloTerminado)
                    FinalizarPorDesconexion("El Host cerró la sala o se perdió la conexión.");
                return;
            }

            _estadoActual = msg.Estado;
            if (!string.IsNullOrWhiteSpace(_estadoActual.UltimoEvento))
                RegistrarBitacora(_estadoActual.UltimoEvento);

            AplicarEstado(_estadoActual);
        }
    }

    private void AplicarEstado(EstadoDueloLan estado)
    {
        _estadoActual = estado;
        CombatienteEstadoLan j1 = estado.Jugador1;
        CombatienteEstadoLan j2 = estado.Jugador2;

        string rec1 = j1.ManaMaximo > 0 ? $" | Maná: {j1.Mana}/{j1.ManaMaximo}" : j1.EnergiaMaxima > 0 ? $" | Energía: {j1.Energia}/{j1.EnergiaMaxima}" : string.Empty;
        _lblJ1Info.Text = $"J1: {j1.Nombre} ({j1.ClaseHeroe} Nv.{j1.Nivel})\nHP: {j1.Vida}/{j1.VidaMaxima}{rec1} | ATK: {j1.AtaqueTotal} | {j1.ResumenArmadura}";
        _pbVidaJ1.Maximum = Math.Max(1, j1.VidaMaxima);
        _pbVidaJ1.Value = Math.Clamp(j1.Vida, 0, _pbVidaJ1.Maximum);
        _pbManaJ1.Visible = j1.ManaMaximo > 0 || j1.EnergiaMaxima > 0;
        if (j1.ManaMaximo > 0)
        {
            _pbManaJ1.Maximum = Math.Max(1, j1.ManaMaximo);
            _pbManaJ1.Value = Math.Clamp(j1.Mana, 0, _pbManaJ1.Maximum);
        }
        else if (j1.EnergiaMaxima > 0)
        {
            _pbManaJ1.Maximum = Math.Max(1, j1.EnergiaMaxima);
            _pbManaJ1.Value = Math.Clamp(j1.Energia, 0, _pbManaJ1.Maximum);
        }

        string rec2 = j2.ManaMaximo > 0 ? $" | Maná: {j2.Mana}/{j2.ManaMaximo}" : j2.EnergiaMaxima > 0 ? $" | Energía: {j2.Energia}/{j2.EnergiaMaxima}" : string.Empty;
        _lblJ2Info.Text = $"J2: {j2.Nombre} ({j2.ClaseHeroe} Nv.{j2.Nivel})\nHP: {j2.Vida}/{j2.VidaMaxima}{rec2} | ATK: {j2.AtaqueTotal} | {j2.ResumenArmadura}";
        _pbVidaJ2.Maximum = Math.Max(1, j2.VidaMaxima);
        _pbVidaJ2.Value = Math.Clamp(j2.Vida, 0, _pbVidaJ2.Maximum);
        _pbManaJ2.Visible = j2.ManaMaximo > 0 || j2.EnergiaMaxima > 0;
        if (j2.ManaMaximo > 0)
        {
            _pbManaJ2.Maximum = Math.Max(1, j2.ManaMaximo);
            _pbManaJ2.Value = Math.Clamp(j2.Mana, 0, _pbManaJ2.Maximum);
        }
        else if (j2.EnergiaMaxima > 0)
        {
            _pbManaJ2.Maximum = Math.Max(1, j2.EnergiaMaxima);
            _pbManaJ2.Value = Math.Clamp(j2.Energia, 0, _pbManaJ2.Maximum);
        }

        if (estado.IndiceGanador is int ganadorIdx)
        {
            _dueloTerminado = true;
            string ganador = ganadorIdx == 1 ? j1.Nombre : j2.Nombre;
            _lblTurno.Text = $"🏆 ¡VICTORIA DE {ganador.ToUpperInvariant()}! — Duelo Finalizado";
            _lblTurno.ForeColor = Color.FromArgb(130, 230, 155);
            ReproducirAnimacion(
                AnimadorConsola.ConstruirFramesVictoriaPvp(j1.ClaseHeroe, j2.ClaseHeroe, ganadorIdx == 1),
                $"VICTORIA 1v1: {ganador}");
        }
        else
        {
            string activo = estado.IndiceJugadorActivo == 1 ? j1.Nombre : j2.Nombre;
            _lblTurno.Text = _modo == ModoDuelo.Local
                ? $"Turno {estado.Turno} — Juega {activo} (J{estado.IndiceJugadorActivo})"
                : (MiTurnoLan()
                    ? $"Turno {estado.Turno} — ¡TU TURNO ({activo})!"
                    : $"Turno {estado.Turno} — Esperando jugada de {activo}...");

            if (estado.IndiceAtacante is int atkIdx && !estado.FueCuracion)
            {
                string nomAtk = atkIdx == 1 ? j1.Nombre : j2.Nombre;
                string nomDef = atkIdx == 1 ? j2.Nombre : j1.Nombre;
                ReproducirAnimacion(
                    AnimadorConsola.ConstruirFramesAtaquePvp(j1.ClaseHeroe, j2.ClaseHeroe, atkIdx == 1, estado.EsHabilidad),
                    $"{nomAtk} -> {nomDef}");
            }
            else if (!_timerAnimacion.Enabled)
            {
                MostrarCuadro(AnimadorConsola.ConstruirCuadroReposoPvp(j1.ClaseHeroe, j2.ClaseHeroe), $"{j1.Nombre} vs {j2.Nombre}");
            }
        }

        ActualizarBotones();
    }

    private bool MiTurnoLan() => _modo switch
    {
        ModoDuelo.Local => true,
        ModoDuelo.HostLan => _estadoActual.IndiceJugadorActivo == 1,
        ModoDuelo.ClienteLan => _estadoActual.IndiceJugadorActivo == 2,
        _ => false
    };

    private void ActualizarBotones()
    {
        bool puedoActuar = !_dueloTerminado && MiTurnoLan() && _estadoActual.IndiceJugadorActivo is 1 or 2;
        SetAccionesHabilitadas(puedoActuar);

        if (_estadoActual.IndiceJugadorActivo is 1 or 2)
        {
            CombatienteEstadoLan activo = _estadoActual.IndiceJugadorActivo == 1 ? _estadoActual.Jugador1 : _estadoActual.Jugador2;
            _btnHabilidad.Text = activo.NombreHabilidadEspecial.Split('(')[0].Trim();
            _btnPocion.Text = $"🧪 Poción ({activo.PocionesRestantes})";
        }
    }

    private void SetAccionesHabilitadas(bool habilitado)
    {
        _btnAtacar.Enabled = habilitado;
        _btnHabilidad.Enabled = habilitado;
        _btnPocion.Enabled = habilitado;
        _btnRendirse.Enabled = habilitado;
    }

    private void FinalizarPorDesconexion(string motivo)
    {
        _dueloTerminado = true;
        _lblTurno.Text = $"🔌 {motivo}";
        _lblTurno.ForeColor = Color.FromArgb(245, 140, 120);
        RegistrarBitacora(motivo);
        SetAccionesHabilitadas(false);
    }

    private void ReproducirAnimacion(List<string[]> frames, string titulo)
    {
        if (frames.Count == 0)
            return;

        _timerAnimacion.Stop();
        _framesPendientes = frames;
        _indiceFrame = 0;
        _tituloAnimacion = titulo;
        MostrarCuadro(frames[0], titulo);
        _timerAnimacion.Start();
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
            if (!_dueloTerminado)
            {
                MostrarCuadro(
                    AnimadorConsola.ConstruirCuadroReposoPvp(_estadoActual.Jugador1.ClaseHeroe, _estadoActual.Jugador2.ClaseHeroe),
                    $"{_estadoActual.Jugador1.Nombre} vs {_estadoActual.Jugador2.Nombre}");
            }
            return;
        }

        MostrarCuadro(_framesPendientes[_indiceFrame], _tituloAnimacion);
    }

    private void MostrarCuadro(string[] cuadro, string titulo)
    {
        _lblVisorArena.Text = $"[ {titulo} ]\n\n" + string.Join("\n", cuadro);
    }

    private void RegistrarBitacora(string mensaje)
    {
        _txtBitacora.AppendText(mensaje + Environment.NewLine);
    }

    private static Button CrearBoton(string texto, Color fondo, Rectangle bounds) => new()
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
