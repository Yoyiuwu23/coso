using System.Runtime.InteropServices;

namespace RpgConsola.Audio;

/// <summary>
/// Reproductor ligero en bucle para música 8-bit en memoria con control de volumen (1 a 10)
/// en tiempo real mediante waveOutSetVolume, sin reiniciar la melodía al cambiar el volumen.
/// </summary>
public sealed class ReproductorMusica8Bits : IDisposable
{
    private const uint SndAsync = 0x0001;
    private const uint SndMemory = 0x0004;
    private const uint SndLoop = 0x0008;
    private const double AmplitudBase = 0.28;

    private readonly byte[] _wavBytes;
    private GCHandle _bufferFijo;
    private bool _reproduciendo;
    private bool _disposed;

    public int NivelVolumen { get; private set; }
    public bool EstaReproduciendo => _reproduciendo;

    public ReproductorMusica8Bits(int nivelVolumenInicial = 5)
    {
        NivelVolumen = Math.Clamp(nivelVolumenInicial, 1, 10);
        _wavBytes = Sintetizador8Bits.GenerarTemaAventuraWav(AmplitudBase);
    }

    public static uint CalcularVolumenStereoWinMm(int nivel1A10)
    {
        int acotado = Math.Clamp(nivel1A10, 1, 10);
        ushort canal = (ushort)Math.Round(acotado * 65535.0 / 10.0);
        return canal | ((uint)canal << 16);
    }

    /// <summary>
    /// Cambia el volumen (1 a 10) sin detener ni reiniciar la pista en reproducción.
    /// </summary>
    public void EstablecerVolumen(int nivel1A10)
    {
        if (_disposed)
            return;

        NivelVolumen = Math.Clamp(nivel1A10, 1, 10);
        AplicarVolumenEnSistema();
    }

    public bool IniciarBucle()
    {
        if (_disposed || _reproduciendo || !OperatingSystem.IsWindows())
            return _reproduciendo;

        try
        {
            AplicarVolumenEnSistema();
            _bufferFijo = GCHandle.Alloc(_wavBytes, GCHandleType.Pinned);
            bool ok = PlaySound(_bufferFijo.AddrOfPinnedObject(), IntPtr.Zero, SndMemory | SndAsync | SndLoop);
            if (!ok)
            {
                LiberarBuffer();
                return false;
            }

            _reproduciendo = true;
            return true;
        }
        catch
        {
            LiberarBuffer();
            return false;
        }
    }

    public void Detener()
    {
        if (!_reproduciendo)
            return;

        if (OperatingSystem.IsWindows())
        {
            try { PlaySound(IntPtr.Zero, IntPtr.Zero, 0); } catch { }
        }

        _reproduciendo = false;
        LiberarBuffer();
    }

    public bool Alternar()
    {
        if (_reproduciendo)
        {
            Detener();
            return false;
        }

        return IniciarBucle();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        Detener();
        if (OperatingSystem.IsWindows())
        {
            try { waveOutSetVolume(IntPtr.Zero, 0xFFFFFFFF); } catch { }
        }
        _disposed = true;
    }

    private void AplicarVolumenEnSistema()
    {
        if (!OperatingSystem.IsWindows())
            return;

        try
        {
            waveOutSetVolume(IntPtr.Zero, CalcularVolumenStereoWinMm(NivelVolumen));
        }
        catch
        {
            // Ignora si el sistema carece de dispositivo de salida activo.
        }
    }

    private void LiberarBuffer()
    {
        if (_bufferFijo.IsAllocated)
            _bufferFijo.Free();
    }

    [DllImport("winmm.dll", SetLastError = true)]
    private static extern bool PlaySound(IntPtr pszSound, IntPtr hmod, uint fdwSound);

    [DllImport("winmm.dll")]
    private static extern int waveOutSetVolume(IntPtr hwo, uint dwVolume);
}
