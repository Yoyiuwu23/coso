using System.Diagnostics;
using System.Net;
using System.Text;
using Markdig;

namespace RpgVentana;

/// <summary>
/// Visor gráfico integrado de Markdown y archivos de estudio con tema oscuro,
/// barra lateral de navegación, historial Atrás/Inicio y enlaces clicables sin depender de editores externos.
/// </summary>
public sealed class FormVisorGuia : Form
{
    private sealed record EntradaDocumento(string Etiqueta, string RutaRelativa);

    private static readonly MarkdownPipeline PipelineMarkdown = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .Build();

    private readonly string _raizSolucion;
    private readonly List<EntradaDocumento> _catalogo;
    private readonly Stack<string> _historialAtras = new();

    private readonly ListBox _lstDocumentos;
    private readonly Button _btnAtras;
    private readonly Button _btnInicio;
    private readonly Button _btnAbrirExterno;
    private readonly Label _lblRutaActual;
    private readonly WebBrowser _visorHtml;

    private string _rutaActual = string.Empty;
    private bool _sincronizandoLista;

    public FormVisorGuia(string raizSolucion, string? rutaRelativaInicial = null)
    {
        _raizSolucion = raizSolucion;
        _catalogo = ConstruirCatalogo();

        Text = "📖 Visor de Guía POO en C# — Las Crónicas de C#";
        ClientSize = new Size(1080, 720);
        MinimumSize = new Size(800, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 20, 28);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        var barraSuperior = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.FromArgb(24, 28, 38),
            Padding = new Padding(10, 7, 10, 7)
        };

        _btnAtras = CrearBotonToolbar("⬅️ Atrás", Color.FromArgb(46, 54, 72), new Rectangle(10, 7, 92, 32));
        _btnAtras.Enabled = false;
        _btnAtras.Click += (_, _) => NavegarAtras();

        _btnInicio = CrearBotonToolbar("🏠 README", Color.FromArgb(46, 118, 210), new Rectangle(108, 7, 104, 32));
        _btnInicio.Click += (_, _) => AbrirDocumentoRelativo("README.md", registrarHistorial: true);

        _lblRutaActual = new Label
        {
            AutoSize = false,
            ForeColor = Color.FromArgb(185, 198, 222),
            Font = new Font("Consolas", 9.5f),
            TextAlign = ContentAlignment.MiddleLeft,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            Bounds = new Rectangle(224, 7, 640, 32)
        };

        _btnAbrirExterno = CrearBotonToolbar("📂 Abrir archivo", Color.FromArgb(46, 54, 72), new Rectangle(926, 7, 140, 32));
        _btnAbrirExterno.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnAbrirExterno.Click += (_, _) => AbrirArchivoExterno();

        barraSuperior.Controls.AddRange(new Control[] { _btnAtras, _btnInicio, _lblRutaActual, _btnAbrirExterno });

        var panelIzquierdo = new Panel
        {
            Dock = DockStyle.Left,
            Width = 278,
            BackColor = Color.FromArgb(22, 25, 34),
            Padding = new Padding(8)
        };

        var lblIndice = new Label
        {
            Text = "📚 Contenido de la Guía",
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.FromArgb(245, 198, 92),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lstDocumentos = new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(26, 30, 42),
            ForeColor = Color.FromArgb(230, 236, 245),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9.2f),
            ItemHeight = 24,
            IntegralHeight = false
        };

        foreach (EntradaDocumento doc in _catalogo)
            _lstDocumentos.Items.Add(doc.Etiqueta);

        _lstDocumentos.SelectedIndexChanged += (_, _) =>
        {
            if (_sincronizandoLista || _lstDocumentos.SelectedIndex < 0)
                return;

            AbrirDocumentoRelativo(_catalogo[_lstDocumentos.SelectedIndex].RutaRelativa, registrarHistorial: true);
        };

        panelIzquierdo.Controls.Add(_lstDocumentos);
        panelIzquierdo.Controls.Add(lblIndice);

        _visorHtml = new WebBrowser
        {
            Dock = DockStyle.Fill,
            AllowWebBrowserDrop = false,
            WebBrowserShortcutsEnabled = true,
            IsWebBrowserContextMenuEnabled = true,
            ScriptErrorsSuppressed = true
        };
        _visorHtml.Navigating += VisorHtml_Navigating;

        Controls.Add(_visorHtml);
        Controls.Add(panelIzquierdo);
        Controls.Add(barraSuperior);

        AbrirDocumentoRelativo(rutaRelativaInicial ?? "README.md", registrarHistorial: false);
    }

    private void AbrirDocumentoRelativo(string rutaRelativa, bool registrarHistorial)
    {
        string rutaCompleta = Path.GetFullPath(Path.Combine(_raizSolucion, rutaRelativa));
        MostrarArchivo(rutaCompleta, registrarHistorial);
    }

    private void MostrarArchivo(string rutaCompleta, bool registrarHistorial)
    {
        if (!File.Exists(rutaCompleta))
        {
            _visorHtml.DocumentText = EnvolverHtmlSimple(
                "<h2>Archivo no encontrado</h2>",
                $"<p>No se encontró <code>{WebUtility.HtmlEncode(rutaCompleta)}</code>.</p>",
                _raizSolucion);
            return;
        }

        if (registrarHistorial &&
            !string.IsNullOrEmpty(_rutaActual) &&
            !string.Equals(_rutaActual, rutaCompleta, StringComparison.OrdinalIgnoreCase))
        {
            _historialAtras.Push(_rutaActual);
        }

        _rutaActual = rutaCompleta;
        _btnAtras.Enabled = _historialAtras.Count > 0;
        _lblRutaActual.Text = Path.GetRelativePath(_raizSolucion, _rutaActual).Replace('\\', '/');

        SincronizarSeleccionEnLista(_rutaActual);

        string contenido = File.ReadAllText(_rutaActual, Encoding.UTF8);
        string ext = Path.GetExtension(_rutaActual).ToLowerInvariant();
        string directorio = Path.GetDirectoryName(_rutaActual) ?? _raizSolucion;

        string cuerpoHtml = ext == ".md"
            ? RenderizarMarkdown(contenido)
            : $"<h1>📄 {WebUtility.HtmlEncode(Path.GetFileName(_rutaActual))}</h1><pre><code>{WebUtility.HtmlEncode(contenido)}</code></pre>";

        _visorHtml.DocumentText = EnvolverHtmlSimple(
            WebUtility.HtmlEncode(Path.GetFileName(_rutaActual)),
            cuerpoHtml,
            directorio);
    }

    private void NavegarAtras()
    {
        if (_historialAtras.Count == 0)
            return;

        string anterior = _historialAtras.Pop();
        MostrarArchivo(anterior, registrarHistorial: false);
    }

    private void VisorHtml_Navigating(object? sender, WebBrowserNavigatingEventArgs e)
    {
        if (e.Url is null)
            return;

        string uri = e.Url.AbsoluteUri;
        if (uri == "about:blank")
            return;

        // Tooltips internos `[término](# "explicación")` o anclas locales
        if (uri.StartsWith("about:blank#", StringComparison.OrdinalIgnoreCase) || uri.EndsWith("#", StringComparison.Ordinal))
        {
            e.Cancel = true;
            return;
        }

        if (e.Url.Scheme is "http" or "https")
        {
            e.Cancel = true;
            try
            {
                Process.Start(new ProcessStartInfo { FileName = uri, UseShellExecute = true });
            }
            catch
            {
                // Ignora fallo al abrir navegador externo.
            }
            return;
        }

        if (e.Url.IsFile)
        {
            e.Cancel = true;
            string destino = e.Url.LocalPath;

            if (File.Exists(destino))
            {
                string ext = Path.GetExtension(destino).ToLowerInvariant();
                if (ext is ".md" or ".txt" or ".cs" or ".csproj" or ".yml" or ".bat" or ".vbs")
                {
                    MostrarArchivo(destino, registrarHistorial: true);
                    return;
                }
            }
            else if (Directory.Exists(destino))
            {
                string readmeEnCarpeta = Path.Combine(destino, "README.md");
                string instruccionesEnCarpeta = Path.Combine(destino, "INSTRUCCIONES.md");
                if (File.Exists(readmeEnCarpeta))
                {
                    MostrarArchivo(readmeEnCarpeta, registrarHistorial: true);
                    return;
                }
                if (File.Exists(instruccionesEnCarpeta))
                {
                    MostrarArchivo(instruccionesEnCarpeta, registrarHistorial: true);
                    return;
                }
            }

            try
            {
                Process.Start(new ProcessStartInfo { FileName = destino, UseShellExecute = true });
            }
            catch
            {
                // Ignora si el sistema no tiene aplicación asociada.
            }
        }
    }

    private void AbrirArchivoExterno()
    {
        if (string.IsNullOrEmpty(_rutaActual) || !File.Exists(_rutaActual))
            return;

        try
        {
            Process.Start(new ProcessStartInfo { FileName = _rutaActual, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo abrir externamente: {ex.Message}", "Visor de Guía", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SincronizarSeleccionEnLista(string rutaCompleta)
    {
        string relativa = Path.GetRelativePath(_raizSolucion, rutaCompleta).Replace('\\', '/');
        int idx = _catalogo.FindIndex(d => string.Equals(d.RutaRelativa, relativa, StringComparison.OrdinalIgnoreCase));

        _sincronizandoLista = true;
        try
        {
            _lstDocumentos.SelectedIndex = idx;
        }
        finally
        {
            _sincronizandoLista = false;
        }
    }

    private static string RenderizarMarkdown(string markdown)
    {
        string html = Markdown.ToHtml(markdown, PipelineMarkdown);

        // Embellece alertas tipo GitHub [!NOTE], [!TIP], [!IMPORTANT], [!WARNING]
        html = html
            .Replace("[!NOTE]", "<span class=\"alerta alerta-note\">ℹ️ NOTA</span><br>")
            .Replace("[!TIP]", "<span class=\"alerta alerta-tip\">💡 CONSEJO</span><br>")
            .Replace("[!IMPORTANT]", "<span class=\"alerta alerta-imp\">📌 IMPORTANTE</span><br>")
            .Replace("[!WARNING]", "<span class=\"alerta alerta-warn\">⚠️ ATENCIÓN</span><br>");

        return html;
    }

    private static string EnvolverHtmlSimple(string titulo, string cuerpoHtml, string directorioBase)
    {
        string baseHref = new Uri(directorioBase.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar).AbsoluteUri;
        return $$"""
            <!DOCTYPE html>
            <html lang="es">
            <head>
              <meta charset="utf-8">
              <meta http-equiv="X-UA-Compatible" content="IE=edge">
              <base href="{{WebUtility.HtmlEncode(baseHref)}}">
              <title>{{titulo}}</title>
              <style>
                body {
                  background-color: #12151e;
                  color: #e4e9f2;
                  font-family: 'Segoe UI', Tahoma, sans-serif;
                  font-size: 15px;
                  line-height: 1.65;
                  margin: 0;
                  padding: 26px 34px 48px 34px;
                }
                h1, h2, h3, h4 {
                  color: #f5c65c;
                  margin-top: 1.3em;
                  margin-bottom: 0.5em;
                  border-bottom: 1px solid #262c3d;
                  padding-bottom: 5px;
                }
                h1 { font-size: 1.85em; margin-top: 0.1em; }
                h2 { font-size: 1.4em; }
                h3, h4 { border-bottom: none; color: #9ecbff; }
                a { color: #6cb6ff; text-decoration: none; }
                a:hover { text-decoration: underline; }
                a[href="#"], a[href$="#"] {
                  color: #7ee787;
                  border-bottom: 1px dotted #7ee787;
                  cursor: help;
                  text-decoration: none;
                }
                code {
                  font-family: 'Consolas', 'Courier New', monospace;
                  background-color: #1e2433;
                  color: #ffd580;
                  padding: 2px 5px;
                  border-radius: 4px;
                  font-size: 0.92em;
                }
                pre {
                  background-color: #0b0d13;
                  border: 1px solid #2b3348;
                  border-radius: 6px;
                  padding: 13px 16px;
                  overflow-x: auto;
                }
                pre code {
                  background-color: transparent;
                  color: #d8e1f0;
                  padding: 0;
                  font-size: 0.92em;
                  line-height: 1.45;
                }
                blockquote {
                  margin: 14px 0;
                  padding: 10px 16px;
                  background-color: #182032;
                  border-left: 4px solid #4d88ff;
                  border-radius: 0 6px 6px 0;
                  color: #d5dff0;
                }
                table {
                  border-collapse: collapse;
                  width: 100%;
                  margin: 16px 0;
                  font-size: 0.94em;
                }
                th, td {
                  border: 1px solid #2e374d;
                  padding: 8px 11px;
                  text-align: left;
                }
                th {
                  background-color: #1c2233;
                  color: #f5c65c;
                  font-weight: bold;
                }
                tr:nth-child(even) td {
                  background-color: #161a26;
                }
                hr {
                  border: none;
                  border-top: 1px solid #2b3348;
                  margin: 22px 0;
                }
                ul, ol { padding-left: 24px; }
                li { margin-bottom: 5px; }
                img { vertical-align: middle; max-width: 100%; }
                .alerta {
                  display: inline-block;
                  font-weight: bold;
                  font-size: 0.85em;
                  margin-bottom: 4px;
                }
                .alerta-tip { color: #7ee787; }
                .alerta-imp { color: #d2a8ff; }
                .alerta-warn { color: #ffa657; }
                .alerta-note { color: #79c0ff; }
              </style>
            </head>
            <body>
              {{cuerpoHtml}}
            </body>
            </html>
            """;
    }

    private static List<EntradaDocumento> ConstruirCatalogo() => new()
    {
        new("🏠 Índice General (README)", "README.md"),
        new("📄 Ruta Rápida (LEEME.txt)", "LEEME.txt"),
        new("🛠️ Requerimientos e IDEs", "REQUERIMIENTOS.md"),
        new("📊 ¿Por Qué C# y No Otro?", "guia/POR_QUE_CSHARP.md"),
        new("📘 00 — Fundamentos y Sintaxis", "guia/00-fundamentos-y-sintaxis-csharp.md"),
        new("🗺️ 01 — Planificación y Diagramas", "guia/01-planificacion-y-diagramas-rpg.md"),
        new("🟢 02 — Clases y Objetos", "guia/02-clases-y-objetos.md"),
        new("🟢 03 — Encapsulamiento", "guia/03-encapsulamiento.md"),
        new("🟡 04 — Herencia y Polimorfismo", "guia/04-herencia-y-polimorfismo.md"),
        new("🟡 05 — Interfaces y Composición", "guia/05-interfaces-y-composicion.md"),
        new("🔴 06 — Genéricos, LINQ y Eventos", "guia/06-colecciones-genericos-y-eventos.md"),
        new("🔴 07 — SOLID y Patrones", "guia/07-arquitectura-y-patrones-rpg.md"),
        new("🎨 08 — Gráficos en Consola", "guia/08-graficos-y-animaciones-consola.md"),
        new("💾 09 — Persistencia SQLite", "guia/09-persistencia-sqlite.md"),
        new("🪟 10 — Modo Ventana WinForms", "guia/10-modo-ventana-y-lanzador.md"),
        new("🧪 11 — Testing y Depuración", "guia/11-testing-y-depuracion.md"),
        new("🌐 12 — Multijugador Local / LAN", "guia/12-multijugador-local-y-lan.md"),
        new("🎵 13 — Música 8-Bits y WAV", "guia/13-audio-8bits-y-sintesis-wav.md"),
        new("⚡ Cheat Sheet POO y C#", "guia/CHEATSHEET_POO_CSHARP.md"),
        new("🧯 Errores Comunes y Stack Trace", "guia/ERRORES_COMUNES_CSHARP.md"),
        new("🎮 Puente a Unity y Godot", "guia/PUENTE_UNITY_GODOT.md"),
        new("🏆 Retos Finales (INSTRUCCIONES)", "ejercicio-final/INSTRUCCIONES.md"),
        new("🧩 Soluciones de Referencia", "ejercicio-final/SOLUCION_REFERENCIA.md")
    };

    private static Button CrearBotonToolbar(string texto, Color fondo, Rectangle bounds) => new()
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
