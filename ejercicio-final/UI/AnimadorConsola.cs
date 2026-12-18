using RpgConsola.Models;

namespace RpgConsola.UI;

/// <summary>
/// Renderizador de gráficos pixelados monocromos y animaciones por consola.
/// Se mantiene separado de Models/ y Engine/ (Principio de Responsabilidad Única).
/// </summary>
public class AnimadorConsola
{
    public bool Habilitado { get; set; } = true;
    public bool TieneUltimaAnimacion => _ultimoFrames is not null;

    private const int AnchoSprite = 15;
    private const int AltoSprite = 6;
    private const int FrameDelayMs = 95; // ~10% más lento que 85 ms para apreciar mejor cada cuadro

    private List<string[]>? _ultimoFrames;
    private string? _ultimoTitulo;

    private static readonly string[] SpriteGuerrero =
    {
        @"   ▄████▄      ",
        @"  ▐█▀  ▀█▌  /| ",
        @"  ▄██████▄ / | ",
        @" ▐▌██████▐▌==╪═",
        @"   ██  ██    | ",
        @"  ▄██  ██▄     "
    };

    private static readonly string[] SpriteMago =
    {
        @"     ▲         ",
        @"   ▄███▄    ✦  ",
        @"  ▀█████▀   |  ",
        @"  ▐░███░▌  /   ",
        @"   █████  /    ",
        @"  ▄█▀ ▀█▄      "
    };

    private static readonly string[] SpriteArquero =
    {
        @"   ▄███▄   )   ",
        @"  ▐█▀ ▀█▌  |\  ",
        @"  ▄█████▄──┼─► ",
        @"  ▐█████▌  |/  ",
        @"   ██ ██   )   ",
        @"  ▄█▀ ▀█▄      "
    };

    private static readonly string[] SpritePaladin =
    {
        @"   ▄███▄   ┼   ",
        @"  █▐═╬═▌█  ║   ",
        @"  ▀█████▀ ═╬═  ",
        @" ▐▓█████▓▌ ║   ",
        @"   ██ ██   ╨   ",
        @"  ▄██ ██▄      "
    };

    private static readonly string[] SpriteGoblin =
    {
        @"  ▀▄   ▄▀      ",
        @"  ▐░▀▄▀░▌      ",
        @"  ▄█████▄  /|  ",
        @" ▐███████▌/    ",
        @"   ██ ██       ",
        @"  ▄█▀ ▀█▄      "
    };

    private static readonly string[] SpriteOrco =
    {
        @"  ▄█████▄      ",
        @" ▐█▀▄ ▄▀█▌ ▄▄  ",
        @" █████████▐▓▓▌ ",
        @" ▐███████▌ ▐▌  ",
        @"  ███ ███  ▐▌  ",
        @" ▄██▀ ▀██▄     "
    };

    private static readonly string[] SpriteCaballero =
    {
        @"  ▄▄███▄▄      ",
        @"  █▐═╬═▌█   ▲  ",
        @" ▄███████▄  ║  ",
        @" ▐▓█████▓▌══╬═ ",
        @"   ██ ██    ║  ",
        @"  ▄██ ██▄      "
    };

    private static readonly string[] SpriteDragon =
    {
        @" ▄▀▄   ▄████▄  ",
        @" █▓▀▄ ▄█▀ ▀██▄ ",
        @" ▀████████████ ",
        @"  ▀█████▀▀███  ",
        @"    ███   ███  ",
        @"   ▄██▀  ▄██▀  "
    };

    private static readonly string[] SpriteVacio =
    {
        "               ",
        "               ",
        "               ",
        "               ",
        "               ",
        "               "
    };

    public void MostrarIntroAnimada()
    {
        if (!Habilitado || Console.IsOutputRedirected)
            return;

        string[][] frames =
        {
            new[]
            {
                "        ░        ",
                "        ░        ",
                "      ░░▓░░      ",
                "        ░        "
            },
            new[]
            {
                "       ▄█▄       ",
                "       ███       ",
                "     ▄▄███▄▄     ",
                "       ▀█▀       "
            },
            new[]
            {
                "      ░▄█▄░      ",
                "     ▒ ███ ▒     ",
                "   ░░▄▄███▄▄░░   ",
                "      ░▀█▀░      "
            },
            new[]
            {
                "       ▄█▄       ",
                "       ███       ",
                "     ══███══     ",
                "       ▀█▀       "
            }
        };

        Console.WriteLine();
        AnimarBloques(frames, FrameDelayMs + 25);
        Console.WriteLine();
    }

    public void MostrarEscenaCombate(Personaje heroe, Enemigo enemigo)
    {
        if (!Habilitado)
            return;

        string[] cuadro = ConstruirCuadroReposo(heroe, enemigo);
        ImprimirCuadroUnico(cuadro, $"{heroe.Nombre} vs {enemigo.Nombre}");
    }

    public static string[] ConstruirCuadroReposo(Personaje heroe, Enemigo enemigo)
    {
        string[] sHeroe = ObtenerSpriteHeroe(heroe);
        string[] sEnemigo = ObtenerSpriteEnemigo(enemigo);
        return ComponerDuelo(
            sHeroe,
            sEnemigo,
            desplazamientoHeroe: 0,
            desplazamientoEnemigo: 0,
            proyectil: null,
            posProyectil: 0,
            parpadeoEnemigo: false,
            parpadeoHeroe: false);
    }

    public static List<string[]> ConstruirFramesAtaqueHeroe(Personaje heroe, Enemigo enemigo, bool esHabilidad)
    {
        string[] sHeroe = ObtenerSpriteHeroe(heroe);
        string[] sEnemigo = ObtenerSpriteEnemigo(enemigo);
        string simboloProyectil = ObtenerSimboloAtaque(heroe, esHabilidad);

        return new List<string[]>
        {
            ComponerDuelo(sHeroe, sEnemigo, 1, 0, simboloProyectil, 2, false, false),
            ComponerDuelo(sHeroe, sEnemigo, 2, 0, simboloProyectil, 7, false, false),
            ComponerDuelo(sHeroe, sEnemigo, 2, 0, simboloProyectil, 12, true, false),
            ComponerDuelo(sHeroe, sEnemigo, 1, 1, "▓▒░", 13, false, false),
            ComponerDuelo(sHeroe, sEnemigo, 0, 0, null, 0, false, false)
        };
    }

    public static List<string[]> ConstruirFramesAtaqueEnemigo(Personaje heroe, Enemigo enemigo)
    {
        string[] sHeroe = ObtenerSpriteHeroe(heroe);
        string[] sEnemigo = ObtenerSpriteEnemigo(enemigo);

        return new List<string[]>
        {
            ComponerDuelo(sHeroe, sEnemigo, 0, -2, "◄══", 11, false, false),
            ComponerDuelo(sHeroe, sEnemigo, 0, -4, "◄▓░", 5, false, false),
            ComponerDuelo(sHeroe, sEnemigo, -1, -2, "░▒▓", 1, false, true),
            ComponerDuelo(sHeroe, sEnemigo, 0, 0, null, 0, false, false)
        };
    }

    public static List<string[]> ConstruirFramesVictoria(Personaje heroe, Enemigo enemigo)
    {
        string[] sHeroe = ObtenerSpriteHeroe(heroe);
        string[] sEnemigo = ObtenerSpriteEnemigo(enemigo);
        string[] disolviendo1 = AplicarMascara(sEnemigo, '▒');
        string[] disolviendo2 = AplicarMascara(sEnemigo, '░');

        return new List<string[]>
        {
            ComponerDuelo(sHeroe, disolviendo1, 1, 0, "✦", 14, false, false),
            ComponerDuelo(sHeroe, disolviendo2, 1, 0, "░", 15, false, false),
            ComponerDuelo(sHeroe, SpriteVacio, 1, 0, null, 0, false, false)
        };
    }

    public static string[] ConstruirCuadroSoloHeroe(Personaje heroe) => ObtenerSpriteHeroe(heroe);

    public static string[] ConstruirCuadroReposoPvp(string claseJ1, string claseJ2)
    {
        return ComponerDuelo(
            ObtenerSpritePorClase(claseJ1),
            ObtenerSpritePorClase(claseJ2),
            0, 0, null, 0, false, false);
    }

    public static List<string[]> ConstruirFramesAtaquePvp(
        string claseJ1,
        string claseJ2,
        bool atacanteEsJ1,
        bool esHabilidad)
    {
        string[] s1 = ObtenerSpritePorClase(claseJ1);
        string[] s2 = ObtenerSpritePorClase(claseJ2);

        if (atacanteEsJ1)
        {
            string proyectil = ObtenerSimboloAtaquePorClase(claseJ1, esHabilidad, haciaDerecha: true);
            return new List<string[]>
            {
                ComponerDuelo(s1, s2, 1, 0, proyectil, 2, false, false),
                ComponerDuelo(s1, s2, 2, 0, proyectil, 7, false, false),
                ComponerDuelo(s1, s2, 2, 0, proyectil, 12, true, false),
                ComponerDuelo(s1, s2, 1, 1, "▓▒░", 13, false, false),
                ComponerDuelo(s1, s2, 0, 0, null, 0, false, false)
            };
        }

        string proyectilIzq = ObtenerSimboloAtaquePorClase(claseJ2, esHabilidad, haciaDerecha: false);
        return new List<string[]>
        {
            ComponerDuelo(s1, s2, 0, -1, proyectilIzq, 11, false, false),
            ComponerDuelo(s1, s2, 0, -2, proyectilIzq, 6, false, false),
            ComponerDuelo(s1, s2, 0, -2, proyectilIzq, 1, false, true),
            ComponerDuelo(s1, s2, -1, -1, "░▒▓", 1, false, false),
            ComponerDuelo(s1, s2, 0, 0, null, 0, false, false)
        };
    }

    public static List<string[]> ConstruirFramesVictoriaPvp(string claseJ1, string claseJ2, bool ganadorEsJ1)
    {
        string[] s1 = ObtenerSpritePorClase(claseJ1);
        string[] s2 = ObtenerSpritePorClase(claseJ2);

        if (ganadorEsJ1)
        {
            return new List<string[]>
            {
                ComponerDuelo(s1, AplicarMascara(s2, '▒'), 1, 0, "✦", 14, false, false),
                ComponerDuelo(s1, AplicarMascara(s2, '░'), 1, 0, "░", 15, false, false),
                ComponerDuelo(s1, SpriteVacio, 1, 0, null, 0, false, false)
            };
        }

        return new List<string[]>
        {
            ComponerDuelo(AplicarMascara(s1, '▒'), s2, 0, -1, "✦", 1, false, false),
            ComponerDuelo(AplicarMascara(s1, '░'), s2, 0, -1, "░", 0, false, false),
            ComponerDuelo(SpriteVacio, s2, 0, -1, null, 0, false, false)
        };
    }

    public void MostrarEscenaPvp(Personaje j1, Personaje j2)
    {
        if (!Habilitado)
            return;

        ImprimirCuadroUnico(ConstruirCuadroReposoPvp(j1.ClaseHeroe, j2.ClaseHeroe), $"{j1.Nombre} vs {j2.Nombre}");
    }

    public void AnimarAtaquePvp(string nombreAtacante, string nombreDefensor, string claseJ1, string claseJ2, bool atacanteEsJ1, bool esHabilidad)
    {
        if (!Habilitado)
            return;

        ReproducirSecuencia(
            ConstruirFramesAtaquePvp(claseJ1, claseJ2, atacanteEsJ1, esHabilidad),
            $"{nombreAtacante} -> {nombreDefensor}");
    }

    public void AnimarVictoriaPvp(string nombreGanador, string claseJ1, string claseJ2, bool ganadorEsJ1)
    {
        if (!Habilitado)
            return;

        ReproducirSecuencia(
            ConstruirFramesVictoriaPvp(claseJ1, claseJ2, ganadorEsJ1),
            $"VICTORIA 1v1: {nombreGanador}");
    }

    public void AnimarAtaqueHeroe(Personaje heroe, Enemigo enemigo, bool esHabilidad)
    {
        if (!Habilitado)
            return;

        ReproducirSecuencia(
            ConstruirFramesAtaqueHeroe(heroe, enemigo, esHabilidad),
            $"{heroe.Nombre} -> {enemigo.Nombre}");
    }

    public void AnimarAtaqueEnemigo(Personaje heroe, Enemigo enemigo)
    {
        if (!Habilitado)
            return;

        ReproducirSecuencia(
            ConstruirFramesAtaqueEnemigo(heroe, enemigo),
            $"{enemigo.Nombre} -> {heroe.Nombre}");
    }

    public void AnimarCuracion(Personaje heroe, string etiqueta)
    {
        if (!Habilitado)
            return;

        const int anchoCuracion = 24;
        string[] sHeroe = ObtenerSpriteHeroe(heroe);
        string[] particulas = { " +   ░   + ", "░  + ▒ +  ░", " ▒  ▀▓▀  ▒ ", "   ✦ + ✦   " };

        var frames = new List<string[]>();
        foreach (string p in particulas)
        {
            var cuadro = new string[AltoSprite + 1];
            cuadro[0] = $"   {p}".PadRight(anchoCuracion);
            for (int i = 0; i < AltoSprite; i++)
                cuadro[i + 1] = $"    {sHeroe[i]}".PadRight(anchoCuracion);
            frames.Add(cuadro);
        }

        ReproducirSecuencia(frames, etiqueta);
    }

    public void AnimarVictoria(Personaje heroe, Enemigo enemigo)
    {
        if (!Habilitado)
            return;

        ReproducirSecuencia(ConstruirFramesVictoria(heroe, enemigo), $"VICTORIA: {heroe.Nombre}");
    }

    public void RepetirUltimaAnimacion()
    {
        if (!Habilitado)
        {
            Console.WriteLine("🎞️ Las animaciones están desactivadas. Actívalas primero desde el menú.");
            return;
        }

        if (_ultimoFrames is null || _ultimoTitulo is null)
        {
            Console.WriteLine("🎞️ Todavía no hay ninguna animación reciente para repetir.");
            return;
        }

        ReproducirSecuencia(_ultimoFrames, $"{_ultimoTitulo} (Repetición)", guardarComoUltima: false);
    }

    private static string[] ComponerDuelo(
        string[] sHeroe,
        string[] sEnemigo,
        int desplazamientoHeroe,
        int desplazamientoEnemigo,
        string? proyectil,
        int posProyectil,
        bool parpadeoEnemigo,
        bool parpadeoHeroe)
    {
        const int anchoArena = 16;
        int anchoTotal = AnchoSprite + anchoArena + AnchoSprite + 6;
        var lineas = new string[AltoSprite];

        for (int y = 0; y < AltoSprite; y++)
        {
            char[] fila = new string(' ', anchoTotal).ToCharArray();

            string lineaH = parpadeoHeroe && y % 2 == 0 ? new string('░', AnchoSprite) : sHeroe[y];
            EscribirEnBuffer(fila, lineaH, 2 + desplazamientoHeroe);

            if (proyectil is not null && y == 2)
                EscribirEnBuffer(fila, proyectil, AnchoSprite + 2 + posProyectil);

            string lineaE = parpadeoEnemigo && y % 2 == 0 ? new string('░', AnchoSprite) : sEnemigo[y];
            EscribirEnBuffer(fila, lineaE, AnchoSprite + anchoArena + 2 + desplazamientoEnemigo);

            lineas[y] = new string(fila);
        }

        return lineas;
    }

    private static void EscribirEnBuffer(char[] buffer, string texto, int inicio)
    {
        for (int i = 0; i < texto.Length; i++)
        {
            int idx = inicio + i;
            if (idx >= 0 && idx < buffer.Length && texto[i] != ' ')
                buffer[idx] = texto[i];
        }
    }

    private static string[] AplicarMascara(string[] sprite, char reemplazo)
    {
        var resultado = new string[sprite.Length];
        for (int i = 0; i < sprite.Length; i++)
        {
            char[] chars = sprite[i].ToCharArray();
            for (int j = 0; j < chars.Length; j++)
            {
                if (chars[j] != ' ')
                    chars[j] = reemplazo;
            }
            resultado[i] = new string(chars);
        }
        return resultado;
    }

    private void ReproducirSecuencia(List<string[]> frames, string titulo, bool guardarComoUltima = true)
    {
        if (frames.Count == 0)
            return;

        if (guardarComoUltima)
        {
            _ultimoFrames = frames;
            _ultimoTitulo = titulo;
        }

        if (Console.IsOutputRedirected)
        {
            // En salida redirigida (ej. pruebas automatizadas) evita SetCursorPosition
            ImprimirCuadroUnico(frames[0], titulo);
            return;
        }

        int ancho = frames[0][0].Length;
        int altoCuadro = frames[0].Length + 1; // líneas del sprite + borde inferior
        string tituloAjustado = titulo.Length > ancho ? titulo[..ancho] : titulo.PadRight(ancho);
        string borde = new string('─', ancho + 2);
        Console.WriteLine($"┌{borde}┐");
        Console.WriteLine($"│ {tituloAjustado} │");

        // Reserva espacio antes para evitar desplazamientos por scroll durante la animación
        for (int i = 0; i < altoCuadro; i++)
            Console.WriteLine();

        int topInicial = Math.Max(0, Console.CursorTop - altoCuadro);
        bool cursorOriginal = OperatingSystem.IsWindows() ? Console.CursorVisible : true;

        try
        {
            Console.CursorVisible = false;
            for (int f = 0; f < frames.Count; f++)
            {
                Console.SetCursorPosition(0, topInicial);
                foreach (string linea in frames[f])
                {
                    Console.WriteLine($"│ {linea} │");
                }
                Console.WriteLine($"└{borde}┘");
                Thread.Sleep(FrameDelayMs);
            }
        }
        finally
        {
            Console.CursorVisible = cursorOriginal;
        }
    }

    private static void ImprimirCuadroUnico(string[] cuadro, string titulo)
    {
        int ancho = cuadro[0].Length;
        string tituloAjustado = titulo.Length > ancho ? titulo[..ancho] : titulo.PadRight(ancho);
        string borde = new string('─', ancho + 2);
        Console.WriteLine($"┌{borde}┐");
        Console.WriteLine($"│ {tituloAjustado} │");
        foreach (string linea in cuadro)
        {
            Console.WriteLine($"│ {linea} │");
        }
        Console.WriteLine($"└{borde}┘");
    }

    private static void AnimarBloques(string[][] frames, int delayMs)
    {
        int alto = frames[0].Length;
        for (int i = 0; i < alto; i++)
            Console.WriteLine();

        int top = Math.Max(0, Console.CursorTop - alto);
        bool cursorOriginal = OperatingSystem.IsWindows() ? Console.CursorVisible : true;

        try
        {
            Console.CursorVisible = false;
            foreach (string[] frame in frames)
            {
                Console.SetCursorPosition(0, top);
                foreach (string linea in frame)
                {
                    Console.WriteLine(linea);
                }
                Thread.Sleep(delayMs);
            }
        }
        finally
        {
            Console.CursorVisible = cursorOriginal;
        }
    }

    private static string[] ObtenerSpriteHeroe(Personaje heroe) => ObtenerSpritePorClase(heroe.ClaseHeroe);

    private static string[] ObtenerSpritePorClase(string claseHeroe) => claseHeroe switch
    {
        "Guerrero" => SpriteGuerrero,
        "Mago" => SpriteMago,
        "Arquero" => SpriteArquero,
        _ when claseHeroe.Contains("Palad", StringComparison.OrdinalIgnoreCase) => SpritePaladin,
        _ => SpriteGuerrero
    };

    private static string[] ObtenerSpriteEnemigo(Enemigo enemigo)
    {
        if (enemigo.Nombre.Contains("Dragón", StringComparison.OrdinalIgnoreCase))
            return SpriteDragon;
        if (enemigo.Nombre.Contains("Caballero", StringComparison.OrdinalIgnoreCase))
            return SpriteCaballero;
        if (enemigo.Nombre.Contains("Orco", StringComparison.OrdinalIgnoreCase))
            return SpriteOrco;

        return SpriteGoblin;
    }

    private static string ObtenerSimboloAtaque(Personaje heroe, bool esHabilidad)
        => ObtenerSimboloAtaquePorClase(heroe.ClaseHeroe, esHabilidad, haciaDerecha: true);

    private static string ObtenerSimboloAtaquePorClase(string claseHeroe, bool esHabilidad, bool haciaDerecha)
    {
        if (haciaDerecha)
        {
            return claseHeroe switch
            {
                "Mago" => esHabilidad ? "◉▓▒░" : "─✦─",
                "Arquero" => esHabilidad ? "═══►" : "──►",
                _ when claseHeroe.Contains("Palad", StringComparison.OrdinalIgnoreCase) => esHabilidad ? "╬✦▓►" : "─╬─",
                _ => esHabilidad ? "▓█▀▄" : "─/─"
            };
        }

        return claseHeroe switch
        {
            "Mago" => esHabilidad ? "░▒▓◉" : "─✦─",
            "Arquero" => esHabilidad ? "◄═══" : "◄──",
            _ when claseHeroe.Contains("Palad", StringComparison.OrdinalIgnoreCase) => esHabilidad ? "◄▓✦╬" : "─╬─",
            _ => esHabilidad ? "▄▀█▓" : "─\\─"
        };
    }
}
