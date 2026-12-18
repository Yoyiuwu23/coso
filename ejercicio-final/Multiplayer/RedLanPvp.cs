using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace RpgConsola.Multiplayer;

/// <summary>
/// Descubrimiento automático de partidas 1v1 en la red WiFi/LAN local mediante UDP broadcast.
/// </summary>
public static class DescubrimientoLan
{
    private static readonly JsonSerializerOptions JsonOpciones = new(JsonSerializerDefaults.Web);

    public static string ObtenerIpLocalIpv4()
    {
        try
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                {
                    continue;
                }

                foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(ip.Address))
                    {
                        return ip.Address.ToString();
                    }
                }
            }
        }
        catch
        {
            // Si el entorno restringe enumerar interfaces, se usa loopback como respaldo.
        }

        return "127.0.0.1";
    }

    public static async Task AnunciarSalaLoopAsync(
        AnuncioSalaLan anuncio,
        CancellationToken ct,
        int puertoUdp = ProtocoloLanPvp.PuertoUdpDescubrimiento)
    {
        using var udp = new UdpClient { EnableBroadcast = true };
        byte[] payload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(anuncio, JsonOpciones));
        var destino = new IPEndPoint(IPAddress.Broadcast, puertoUdp);

        while (!ct.IsCancellationRequested)
        {
            try
            {
                await udp.SendAsync(payload, payload.Length, destino);
            }
            catch (SocketException)
            {
                // Algunas redes WiFi bloquean broadcast; el host igual acepta conexión por IP directa.
            }

            try
            {
                await Task.Delay(1200, ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    public static async Task<IReadOnlyList<SalaLanEncontrada>> BuscarSalasAsync(
        TimeSpan duracion,
        CancellationToken ct,
        int puertoUdp = ProtocoloLanPvp.PuertoUdpDescubrimiento)
    {
        var encontradas = new Dictionary<string, SalaLanEncontrada>(StringComparer.Ordinal);

        using var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, puertoUdp));

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(duracion);

        while (!timeoutCts.IsCancellationRequested)
        {
            try
            {
                UdpReceiveResult paquete = await udp.ReceiveAsync(timeoutCts.Token);
                string json = Encoding.UTF8.GetString(paquete.Buffer);
                AnuncioSalaLan? anuncio = JsonSerializer.Deserialize<AnuncioSalaLan>(json, JsonOpciones);
                if (anuncio is null)
                    continue;

                string ip = paquete.RemoteEndPoint.Address.ToString();
                string clave = $"{ip}:{anuncio.PuertoTcp}";
                encontradas[clave] = new SalaLanEncontrada(
                    anuncio.NombreSala,
                    anuncio.NombreHost,
                    anuncio.ClaseHost,
                    anuncio.NivelHost,
                    ip,
                    anuncio.PuertoTcp,
                    DateTime.UtcNow);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (JsonException)
            {
                // Ignora paquetes ajenos en el puerto.
            }
        }

        return encontradas.Values.OrderBy(s => s.NombreSala).ToList();
    }
}

/// <summary>
/// Canal TCP por mensajes JSON delimitados por salto de línea para el duelo 1v1 en red local.
/// </summary>
public sealed class CanalLanPvp : IAsyncDisposable, IDisposable
{
    private static readonly JsonSerializerOptions JsonOpciones = new(JsonSerializerDefaults.Web);
    private static readonly Encoding Utf8SinBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private readonly TcpClient _cliente;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;
    private bool _disposed;

    public CanalLanPvp(TcpClient cliente)
    {
        _cliente = cliente;
        NetworkStream stream = cliente.GetStream();
        _reader = new StreamReader(stream, Utf8SinBom);
        _writer = new StreamWriter(stream, Utf8SinBom) { AutoFlush = true };
    }

    public async Task EnviarAsync(MensajeRedPvp mensaje, CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        string linea = JsonSerializer.Serialize(mensaje, JsonOpciones);
        await _writer.WriteLineAsync(linea.AsMemory(), ct);
    }

    public async Task<MensajeRedPvp?> RecibirAsync(CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        string? linea = await _reader.ReadLineAsync(ct);
        if (linea is null)
            return null;

        return JsonSerializer.Deserialize<MensajeRedPvp>(linea, JsonOpciones);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _reader.Dispose();
        _writer.Dispose();
        _cliente.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}

/// <summary>
/// Servidor de sala LAN 1v1: escucha conexión TCP y opcionalmente anuncia la sala por UDP.
/// </summary>
public sealed class ServidorLanPvp : IDisposable
{
    private readonly TcpListener _listener;

    public int PuertoTcp { get; }

    public ServidorLanPvp(int puertoTcp = ProtocoloLanPvp.PuertoTcpPorDefecto)
    {
        _listener = new TcpListener(IPAddress.Any, puertoTcp);
        _listener.Start();
        PuertoTcp = ((IPEndPoint)_listener.LocalEndpoint).Port;
    }

    public async Task<(CanalLanPvp Canal, HeroeSnapshot HeroeCliente)> EsperarRivalAsync(
        AnuncioSalaLan? anuncioUdp,
        CancellationToken ct)
    {
        using var udpCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        Task? tareaAnuncio = anuncioUdp is not null
            ? DescubrimientoLan.AnunciarSalaLoopAsync(
                anuncioUdp with { PuertoTcp = PuertoTcp },
                udpCts.Token)
            : null;

        try
        {
            TcpClient tcp = await _listener.AcceptTcpClientAsync(ct);
            var canal = new CanalLanPvp(tcp);

            MensajeRedPvp? hola = await canal.RecibirAsync(ct);
            if (hola is null || hola.Tipo != "HOLA" || hola.Heroe is null)
            {
                canal.Dispose();
                throw new InvalidOperationException("El rival se conectó, pero no envió su héroe correctamente.");
            }

            return (canal, hola.Heroe);
        }
        finally
        {
            udpCts.Cancel();
            if (tareaAnuncio is not null)
            {
                try { await tareaAnuncio; } catch { /* cancelación esperada */ }
            }
        }
    }

    public void Dispose() => _listener.Stop();
}

/// <summary>
/// Conector cliente TCP para unirse a una sala LAN 1v1 usando el héroe guardado del jugador.
/// </summary>
public static class ClienteLanPvp
{
    public static async Task<CanalLanPvp> ConectarAsync(
        string ipHost,
        int puertoTcp,
        HeroeSnapshot miHeroe,
        CancellationToken ct = default)
    {
        var tcp = new TcpClient();
        await tcp.ConnectAsync(ipHost.Trim(), puertoTcp, ct);

        var canal = new CanalLanPvp(tcp);
        await canal.EnviarAsync(new MensajeRedPvp("HOLA", Heroe: miHeroe), ct);
        return canal;
    }
}
