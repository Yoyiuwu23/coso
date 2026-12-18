using System.Text;

namespace RpgConsola.Audio;

public readonly record struct NotaMusical(double FrecuenciaHz, double DuracionSegundos);

/// <summary>
/// Sintetizador 100% procedural de audio 8-bit en memoria (formato WAV PCM 16-bit mono).
/// Genera melodía original libre de derechos sin archivos MP3 ni dependencias externas.
/// </summary>
public static class Sintetizador8Bits
{
    public const int FrecuenciaMuestreo = 22050;

    /// <summary>
    /// Genera un bucle corto estilo RPG retro (onda cuadrada suave + bajo triangular).
    /// </summary>
    public static byte[] GenerarTemaAventuraWav(double volumen = 0.14)
    {
        // Escala La menor (A4=440, C5=523.25, D5=587.33, E5=659.25, G4=392.00, F4=349.23, E4=329.63)
        const double negra = 0.28;
        const double corchea = 0.14;
        const double blanca = 0.56;

        NotaMusical[] melodia =
        {
            new(440.00, corchea), new(523.25, corchea), new(659.25, negra),  new(587.33, corchea), new(523.25, corchea),
            new(493.88, negra),  new(440.00, corchea), new(392.00, corchea), new(440.00, blanca),

            new(349.23, corchea), new(440.00, corchea), new(523.25, negra),  new(493.88, corchea), new(440.00, corchea),
            new(392.00, negra),  new(329.63, negra),   new(440.00, blanca),

            new(523.25, corchea), new(587.33, corchea), new(659.25, negra),  new(783.99, corchea), new(659.25, corchea),
            new(587.33, negra),  new(523.25, corchea), new(493.88, corchea), new(523.25, blanca),

            new(440.00, corchea), new(493.88, corchea), new(523.25, corchea), new(440.00, corchea), new(392.00, negra),
            new(329.63, negra),  new(440.00, blanca),  new(0.0, corchea)
        };

        // Bajo suave una octava más grave para dar cuerpo de consola 8-bit
        double[] bajosPorNota =
        {
            110.00, 110.00, 110.00, 110.00, 110.00,
            98.00,  98.00,  98.00,  110.00,

            87.31,  87.31,  87.31,  87.31,  87.31,
            98.00,  82.41,  110.00,

            130.81, 130.81, 130.81, 130.81, 130.81,
            98.00,  98.00,  98.00,  130.81,

            110.00, 110.00, 110.00, 110.00, 98.00,
            82.41,  110.00, 0.0
        };

        return SintetizarNotasAWav(melodia, bajosPorNota, volumen);
    }

    public static byte[] SintetizarNotasAWav(
        IReadOnlyList<NotaMusical> melodia,
        IReadOnlyList<double>? bajos = null,
        double volumen = 0.14)
    {
        double vol = Math.Clamp(volumen, 0.01, 0.50);
        var muestras = new List<short>();

        for (int idx = 0; idx < melodia.Count; idx++)
        {
            NotaMusical nota = melodia[idx];
            double freqBajo = bajos is not null && idx < bajos.Count ? bajos[idx] : 0.0;
            int totalMuestras = Math.Max(1, (int)Math.Round(nota.DuracionSegundos * FrecuenciaMuestreo));
            int fadeMuestras = Math.Min(totalMuestras / 4, (int)(0.012 * FrecuenciaMuestreo));

            for (int i = 0; i < totalMuestras; i++)
            {
                double t = (double)i / FrecuenciaMuestreo;

                double ondaPrincipal = nota.FrecuenciaHz > 0
                    ? (Math.Sin(2.0 * Math.PI * nota.FrecuenciaHz * t) >= 0 ? 1.0 : -1.0)
                    : 0.0;

                double ondaBajo = freqBajo > 0
                    ? OndaTriangular(freqBajo, t)
                    : 0.0;

                // Envolvente corta de entrada/salida para evitar clicks entre notas
                double env = 1.0;
                if (fadeMuestras > 0)
                {
                    if (i < fadeMuestras)
                        env = (double)i / fadeMuestras;
                    else if (i > totalMuestras - fadeMuestras)
                        env = (double)(totalMuestras - i) / fadeMuestras;
                }

                double mezcla = (ondaPrincipal * 0.65 + ondaBajo * 0.35) * vol * env;
                short muestra = (short)Math.Clamp(mezcla * short.MaxValue, short.MinValue, short.MaxValue);
                muestras.Add(muestra);
            }
        }

        return ConstruirArchivoWav(muestras);
    }

    private static double OndaTriangular(double frecuenciaHz, double tiempoSeg)
    {
        double fase = (tiempoSeg * frecuenciaHz) % 1.0;
        return 4.0 * Math.Abs(fase - 0.5) - 1.0;
    }

    private static byte[] ConstruirArchivoWav(IReadOnlyList<short> muestras)
    {
        const short canales = 1;
        const short bitsPorMuestra = 16;
        int subchunk2Size = muestras.Count * canales * (bitsPorMuestra / 8);
        int chunkSize = 36 + subchunk2Size;

        using var ms = new MemoryStream(44 + subchunk2Size);
        using var writer = new BinaryWriter(ms, Encoding.ASCII);

        // Cabecera RIFF / WAVE estándar de 44 bytes
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(chunkSize);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16); // Tamaño subchunk PCM
        writer.Write((short)1); // Formato PCM sin compresión
        writer.Write(canales);
        writer.Write(FrecuenciaMuestreo);
        writer.Write(FrecuenciaMuestreo * canales * (bitsPorMuestra / 8));
        writer.Write((short)(canales * (bitsPorMuestra / 8)));
        writer.Write(bitsPorMuestra);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(subchunk2Size);

        foreach (short m in muestras)
            writer.Write(m);

        return ms.ToArray();
    }
}
