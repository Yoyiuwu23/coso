using System.Text;
using RpgConsola.Audio;
using Xunit;

namespace RpgConsola.Tests;

/// <summary>
/// Verifica la síntesis procedural de audio 8-bit WAV PCM en memoria (multiplataforma).
/// </summary>
public class Audio8BitsTests
{
    [Fact]
    public void Sintetizador8Bits_GeneraWavPcm16BitsValido()
    {
        byte[] wav = Sintetizador8Bits.GenerarTemaAventuraWav(volumen: 0.14);

        Assert.True(wav.Length > 44);
        Assert.Equal("RIFF", Encoding.ASCII.GetString(wav, 0, 4));
        Assert.Equal("WAVE", Encoding.ASCII.GetString(wav, 8, 4));
        Assert.Equal("fmt ", Encoding.ASCII.GetString(wav, 12, 4));
        Assert.Equal("data", Encoding.ASCII.GetString(wav, 36, 4));

        short formatoPcm = BitConverter.ToInt16(wav, 20);
        short canales = BitConverter.ToInt16(wav, 22);
        int sampleRate = BitConverter.ToInt32(wav, 24);
        short bitsPorMuestra = BitConverter.ToInt16(wav, 34);
        int tamDatos = BitConverter.ToInt32(wav, 40);

        Assert.Equal(1, formatoPcm);
        Assert.Equal(1, canales);
        Assert.Equal(Sintetizador8Bits.FrecuenciaMuestreo, sampleRate);
        Assert.Equal(16, bitsPorMuestra);
        Assert.Equal(wav.Length - 44, tamDatos);

        // Verifica que contenga señal de audio real no silenciosa
        bool hayMuestraNoCero = false;
        for (int i = 44; i + 1 < wav.Length; i += 2)
        {
            if (BitConverter.ToInt16(wav, i) != 0)
            {
                hayMuestraNoCero = true;
                break;
            }
        }
        Assert.True(hayMuestraNoCero);
    }

    [Fact]
    public void ReproductorMusica8Bits_AcotaVolumenEntre1Y10()
    {
        using var reproductor = new ReproductorMusica8Bits(nivelVolumenInicial: 5);
        Assert.Equal(5, reproductor.NivelVolumen);

        reproductor.EstablecerVolumen(-3);
        Assert.Equal(1, reproductor.NivelVolumen);

        reproductor.EstablecerVolumen(42);
        Assert.Equal(10, reproductor.NivelVolumen);

        byte[] wavBajo = Sintetizador8Bits.GenerarTemaAventuraWav(0.03);
        byte[] wavAlto = Sintetizador8Bits.GenerarTemaAventuraWav(0.30);
        short picoBajo = Enumerable.Range(0, (wavBajo.Length - 44) / 2).Max(i => Math.Abs(BitConverter.ToInt16(wavBajo, 44 + i * 2)));
        short picoAlto = Enumerable.Range(0, (wavAlto.Length - 44) / 2).Max(i => Math.Abs(BitConverter.ToInt16(wavAlto, 44 + i * 2)));

        Assert.True(picoAlto > picoBajo);

        uint vol1 = ReproductorMusica8Bits.CalcularVolumenStereoWinMm(1);
        uint vol10 = ReproductorMusica8Bits.CalcularVolumenStereoWinMm(10);
        Assert.True(vol10 > vol1);
        Assert.Equal(0xFFFFFFFFu, vol10);
    }
}
