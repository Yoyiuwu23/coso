using RpgConsola.Data;
using RpgConsola.Models;
using RpgConsola.Multiplayer;

namespace RpgVentana;

/// <summary>
/// Configurador de Duelo 1v1 usando héroes guardados en SQLite:
/// permite jugar Local (mismo PC) o LAN por WiFi (Host / Cliente).
/// </summary>
public sealed class FormConfigurarPvp : Form
{
    private readonly RepositorioPartidas _repositorio;
    private IReadOnlyList<ResumenPartida> _partidas = Array.Empty<ResumenPartida>();

    private readonly RadioButton _rbLocal;
    private readonly RadioButton _rbHostLan;
    private readonly RadioButton _rbClienteLan;

    private readonly ListBox _lstHeroe1;
    private readonly ListBox _lstHeroe2;
    private readonly GroupBox _grpRivalLocal;
    private readonly GroupBox _grpHostLan;
    private readonly GroupBox _grpClienteLan;

    private readonly Label _lblIpHost;
    private readonly Label _lblEstadoHost;
    private readonly Button _btnAbrirSala;

    private readonly Button _btnBuscarWifi;
    private readonly ListBox _lstSalasLan;
    private readonly TextBox _txtIpManual;
    private readonly TextBox _txtPuertoManual;
    private readonly Label _lblEstadoCliente;
    private readonly Button _btnConectarLan;

    private CancellationTokenSource? _ctsRed;
    private ServidorLanPvp? _servidorActivo;

    public FormConfigurarPvp(RepositorioPartidas repositorio)
    {
        _repositorio = repositorio;

        Text = "⚔️ Duelo 1v1 PvP — Local o LAN WiFi";
        ClientSize = new Size(780, 490);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(20, 22, 30);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        var grpModo = new GroupBox
        {
            Text = "1. Elige el modo de Duelo 1v1 (sin riesgo para tu campaña SQLite)",
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(16, 12, 748, 66)
        };

        _rbLocal = new RadioButton
        {
            Text = "🏠 Local (mismo PC por turnos)",
            ForeColor = Color.White,
            Checked = true,
            Bounds = new Rectangle(16, 26, 225, 26)
        };
        _rbHostLan = new RadioButton
        {
            Text = "📡 LAN WiFi — Crear Sala (Host)",
            ForeColor = Color.White,
            Bounds = new Rectangle(252, 26, 240, 26)
        };
        _rbClienteLan = new RadioButton
        {
            Text = "🔌 LAN WiFi — Unirse (Cliente)",
            ForeColor = Color.White,
            Bounds = new Rectangle(504, 26, 230, 26)
        };

        _rbLocal.CheckedChanged += (_, _) => ActualizarPanelModo();
        _rbHostLan.CheckedChanged += (_, _) => ActualizarPanelModo();
        _rbClienteLan.CheckedChanged += (_, _) => ActualizarPanelModo();
        grpModo.Controls.AddRange(new Control[] { _rbLocal, _rbHostLan, _rbClienteLan });

        var grpHeroe1 = new GroupBox
        {
            Text = "2. Tu Héroe Guardado (SQLite)",
            ForeColor = Color.FromArgb(130, 210, 160),
            Bounds = new Rectangle(16, 88, 360, 384)
        };

        _lstHeroe1 = new ListBox
        {
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(12, 28, 336, 294)
        };

        var btnGestionar = CrearBoton("🆕 Crear / Gestionar Héroes", Color.FromArgb(42, 48, 64), new Rectangle(12, 332, 336, 38));
        btnGestionar.Click += (_, _) => AbrirCreadorHeroes();
        grpHeroe1.Controls.AddRange(new Control[] { _lstHeroe1, btnGestionar });

        // Panel derecho A: Local 1v1
        _grpRivalLocal = new GroupBox
        {
            Text = "3. Héroe Rival (Jugador 2 — mismo PC)",
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(390, 88, 374, 384)
        };

        _lstHeroe2 = new ListBox
        {
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(12, 28, 350, 294)
        };

        var btnIniciarLocal = CrearBoton("⚔️ Iniciar Duelo 1v1 Local", Color.FromArgb(46, 118, 210), new Rectangle(12, 332, 350, 38));
        btnIniciarLocal.Click += (_, _) => IniciarDueloLocal();
        _grpRivalLocal.Controls.AddRange(new Control[] { _lstHeroe2, btnIniciarLocal });

        // Panel derecho B: Host LAN
        _grpHostLan = new GroupBox
        {
            Text = "3. Crear Sala LAN (mismo WiFi)",
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(390, 88, 374, 384),
            Visible = false
        };

        _lblIpHost = new Label
        {
            Text = $"Tu IP WiFi / LAN: {DescubrimientoLan.ObtenerIpLocalIpv4()}\nPuerto TCP: {ProtocoloLanPvp.PuertoTcpPorDefecto}",
            ForeColor = Color.FromArgb(215, 225, 240),
            Font = new Font("Consolas", 10.5f, FontStyle.Bold),
            Bounds = new Rectangle(16, 36, 342, 54)
        };

        var lblTipFirewall = new Label
        {
            Text = "La sala se anuncia automáticamente por UDP en el WiFi.\nSi Windows Firewall pregunta, permite acceso en red Privada.",
            ForeColor = Color.FromArgb(165, 175, 195),
            Bounds = new Rectangle(16, 98, 342, 46)
        };

        _lblEstadoHost = new Label
        {
            Text = "Estado: Listo para abrir sala.",
            ForeColor = Color.FromArgb(130, 210, 160),
            Bounds = new Rectangle(16, 162, 342, 52)
        };

        _btnAbrirSala = CrearBoton("📡 Abrir Sala LAN y Esperar Rival", Color.FromArgb(46, 130, 82), new Rectangle(16, 332, 342, 38));
        _btnAbrirSala.Click += async (_, _) => await AlternarSalaHostAsync();
        _grpHostLan.Controls.AddRange(new Control[] { _lblIpHost, lblTipFirewall, _lblEstadoHost, _btnAbrirSala });

        // Panel derecho C: Cliente LAN
        _grpClienteLan = new GroupBox
        {
            Text = "3. Unirse a Sala LAN (mismo WiFi)",
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(390, 88, 374, 384),
            Visible = false
        };

        _btnBuscarWifi = CrearBoton("🔍 Buscar Salas en WiFi", Color.FromArgb(56, 76, 120), new Rectangle(14, 28, 346, 34));
        _btnBuscarWifi.Click += async (_, _) => await BuscarSalasWifiAsync();

        var lblIp = new Label { Text = "IP del Host:", Bounds = new Rectangle(14, 212, 110, 22), ForeColor = Color.FromArgb(215, 220, 232) };
        _txtIpManual = new TextBox
        {
            Text = "127.0.0.1",
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(14, 236, 234, 26)
        };

        var lblPuerto = new Label { Text = "Puerto:", Bounds = new Rectangle(258, 212, 90, 22), ForeColor = Color.FromArgb(215, 220, 232) };
        _txtPuertoManual = new TextBox
        {
            Text = ProtocoloLanPvp.PuertoTcpPorDefecto.ToString(),
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(258, 236, 102, 26)
        };

        _lstSalasLan = new ListBox
        {
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(14, 70, 346, 130)
        };
        _lstSalasLan.SelectedIndexChanged += (_, _) =>
        {
            if (_lstSalasLan.SelectedItem is SalaLanEncontrada sala)
            {
                _txtIpManual.Text = sala.IpHost;
                _txtPuertoManual.Text = sala.PuertoTcp.ToString();
            }
        };

        _lblEstadoCliente = new Label
        {
            Text = "Busca en WiFi o escribe la IP del Host.",
            ForeColor = Color.FromArgb(165, 175, 195),
            Bounds = new Rectangle(14, 274, 346, 46)
        };

        _btnConectarLan = CrearBoton("🔌 Conectar y Combatir 1v1", Color.FromArgb(46, 118, 210), new Rectangle(14, 332, 346, 38));
        _btnConectarLan.Click += async (_, _) => await ConectarComoClienteAsync();
        _grpClienteLan.Controls.AddRange(new Control[]
        {
            _btnBuscarWifi, _lstSalasLan, lblIp, _txtIpManual, lblPuerto, _txtPuertoManual, _lblEstadoCliente, _btnConectarLan
        });

        Controls.AddRange(new Control[] { grpModo, grpHeroe1, _grpRivalLocal, _grpHostLan, _grpClienteLan });
        RecargarHeroes();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CancelarRedActiva();
        base.OnFormClosing(e);
    }

    private void RecargarHeroes()
    {
        _partidas = _repositorio.ListarPartidas();
        _lstHeroe1.Items.Clear();
        _lstHeroe2.Items.Clear();

        foreach (ResumenPartida p in _partidas)
        {
            string etiqueta = $"{p.NombreHeroe} ({p.ClaseHeroe} Nv.{p.Nivel} | Sala {p.SalaActual})";
            _lstHeroe1.Items.Add(etiqueta);
            _lstHeroe2.Items.Add(etiqueta);
        }

        if (_lstHeroe1.Items.Count > 0)
            _lstHeroe1.SelectedIndex = 0;

        if (_lstHeroe2.Items.Count > 1)
            _lstHeroe2.SelectedIndex = 1;
        else if (_lstHeroe2.Items.Count == 1)
            _lstHeroe2.SelectedIndex = 0;
    }

    private void ActualizarPanelModo()
    {
        CancelarRedActiva();
        _grpRivalLocal.Visible = _rbLocal.Checked;
        _grpHostLan.Visible = _rbHostLan.Checked;
        _grpClienteLan.Visible = _rbClienteLan.Checked;
    }

    private void AbrirCreadorHeroes()
    {
        using var selector = new FormInicioPartida(_repositorio);
        selector.ShowDialog(this);
        RecargarHeroes();
    }

    private Personaje? CargarHeroeClonado(ListBox lista, string etiqueta)
    {
        if (lista.SelectedIndex < 0 || lista.SelectedIndex >= _partidas.Count)
        {
            MessageBox.Show(
                $"Primero crea o selecciona un héroe guardado para {etiqueta}.",
                "Falta Héroe Guardado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return null;
        }

        PartidaCargada? cargada = _repositorio.CargarPartida(_partidas[lista.SelectedIndex].Id);
        if (cargada is null)
            return null;

        Personaje clon = HeroeSnapshot.DesdePersonaje(cargada.Heroe).ReconstruirParaDuelo();
        clon.RetosActivos.CopiarDesde(cargada.Heroe.RetosActivos, cargada.Heroe.Inventario, clon.Inventario);
        return clon;
    }

    private void IniciarDueloLocal()
    {
        Personaje? j1 = CargarHeroeClonado(_lstHeroe1, "Jugador 1");
        if (j1 is null)
            return;

        Personaje? j2 = CargarHeroeClonado(_lstHeroe2, "Jugador 2");
        if (j2 is null)
            return;

        Hide();
        try
        {
            using var arena = FormDueloPvp.CrearLocal(j1, j2);
            arena.ShowDialog();
        }
        finally
        {
            Show();
        }
    }

    private async Task AlternarSalaHostAsync()
    {
        if (_servidorActivo is not null)
        {
            CancelarRedActiva();
            _lblEstadoHost.Text = "Sala cancelada.";
            _btnAbrirSala.Text = "📡 Abrir Sala LAN y Esperar Rival";
            return;
        }

        Personaje? j1 = CargarHeroeClonado(_lstHeroe1, "Host (Jugador 1)");
        if (j1 is null)
            return;

        try
        {
            _ctsRed = new CancellationTokenSource();
            _servidorActivo = new ServidorLanPvp(ProtocoloLanPvp.PuertoTcpPorDefecto);
            _lblIpHost.Text = $"Tu IP WiFi / LAN: {DescubrimientoLan.ObtenerIpLocalIpv4()}\nPuerto TCP: {_servidorActivo.PuertoTcp}";
            _lblEstadoHost.Text = $"⏳ Esperando rival para {j1.Nombre} ({j1.ClaseHeroe} Nv.{j1.Nivel})...";
            _btnAbrirSala.Text = "✖️ Cancelar Espera";

            var anuncio = new AnuncioSalaLan(
                $"Sala de {j1.Nombre}",
                j1.Nombre,
                j1.ClaseHeroe,
                j1.Nivel,
                _servidorActivo.PuertoTcp);

            (CanalLanPvp canal, HeroeSnapshot rivalDto) = await _servidorActivo.EsperarRivalAsync(anuncio, _ctsRed.Token);

            _servidorActivo.Dispose();
            _servidorActivo = null;
            _btnAbrirSala.Text = "📡 Abrir Sala LAN y Esperar Rival";
            _lblEstadoHost.Text = $"✅ ¡Conectado contra {rivalDto.Nombre}!";

            Personaje j2 = rivalDto.ReconstruirParaDuelo();
            Hide();
            try
            {
                using (canal)
                using (var arena = FormDueloPvp.CrearHostLan(j1, j2, canal))
                {
                    arena.ShowDialog();
                }
            }
            finally
            {
                Show();
                _lblEstadoHost.Text = "Estado: Listo para abrir nueva sala.";
            }
        }
        catch (OperationCanceledException)
        {
            // Cancelado por el usuario.
        }
        catch (Exception ex)
        {
            _lblEstadoHost.Text = $"⚠️ Error: {ex.Message}";
            CancelarRedActiva();
            _btnAbrirSala.Text = "📡 Abrir Sala LAN y Esperar Rival";
        }
    }

    private async Task BuscarSalasWifiAsync()
    {
        _btnBuscarWifi.Enabled = false;
        _lblEstadoCliente.Text = "🔍 Escaneando WiFi (2.5 segundos)...";
        _lstSalasLan.Items.Clear();

        try
        {
            IReadOnlyList<SalaLanEncontrada> salas = await DescubrimientoLan.BuscarSalasAsync(
                TimeSpan.FromSeconds(2.5),
                CancellationToken.None);

            foreach (SalaLanEncontrada sala in salas)
                _lstSalasLan.Items.Add(sala);

            if (salas.Count > 0)
            {
                _lstSalasLan.SelectedIndex = 0;
                _lblEstadoCliente.Text = $"✅ Se encontraron {salas.Count} sala(s). Pulsa Conectar.";
            }
            else
            {
                _lblEstadoCliente.Text = "📭 Sin anuncios automáticos. Ingresa la IP del Host abajo.";
            }
        }
        catch (Exception ex)
        {
            _lblEstadoCliente.Text = $"⚠️ No se pudo escanear UDP ({ex.Message}). Usa IP manual.";
        }
        finally
        {
            _btnBuscarWifi.Enabled = true;
        }
    }

    private async Task ConectarComoClienteAsync()
    {
        Personaje? miHeroe = CargarHeroeClonado(_lstHeroe1, "tu héroe");
        if (miHeroe is null)
            return;

        if (!int.TryParse(_txtPuertoManual.Text.Trim(), out int puerto) || puerto <= 0 || puerto > 65535)
        {
            MessageBox.Show("Puerto TCP inválido.", "LAN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string ip = _txtIpManual.Text.Trim();
        if (string.IsNullOrWhiteSpace(ip))
            return;

        _btnConectarLan.Enabled = false;
        _lblEstadoCliente.Text = $"🔌 Conectando a {ip}:{puerto}...";

        try
        {
            CanalLanPvp canal = await ClienteLanPvp.ConectarAsync(ip, puerto, HeroeSnapshot.DesdePersonaje(miHeroe));
            Hide();
            try
            {
                using (canal)
                using (var arena = FormDueloPvp.CrearClienteLan(canal))
                {
                    arena.ShowDialog();
                }
            }
            finally
            {
                Show();
                _lblEstadoCliente.Text = "Busca en WiFi o escribe la IP del Host.";
            }
        }
        catch (Exception ex)
        {
            _lblEstadoCliente.Text = $"❌ Error al conectar: {ex.Message}";
        }
        finally
        {
            _btnConectarLan.Enabled = true;
        }
    }

    private void CancelarRedActiva()
    {
        _ctsRed?.Cancel();
        _ctsRed?.Dispose();
        _ctsRed = null;

        _servidorActivo?.Dispose();
        _servidorActivo = null;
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
