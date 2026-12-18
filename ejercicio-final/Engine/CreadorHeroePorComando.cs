using System.Globalization;
using System.Reflection;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Engine;

public sealed record ResultadoComandoHeroe(
    bool Exito,
    Personaje? Heroe,
    string Mensaje);

/// <summary>
/// Interpreta comandos de creación de personajes dentro del juego (ej. "/crear Paladin Uther hp=140 atk=15").
/// Si el estudiante ya programó una clase real heredada de Personaje (como Paladin.cs), la instancia por reflexión;
/// de lo contrario crea un HeroePersonalizado jugable y guardable en SQLite.
/// </summary>
public static class CreadorHeroePorComando
{
    public const string EjemploComando = "/crear Paladin Uther";

    public static string ObtenerAyudaComandos() =>
        "Formatos válidos:\r\n" +
        "  • /crear Paladin Uther\r\n" +
        "  • /crear Paladin Uther hp=140 atk=15 cura=25 mult=1.5\r\n" +
        "  • /crear Guerrero Thorin  |  /crear Mago Elara  |  /crear Arquero Robin";

    public static ResultadoComandoHeroe CrearDesdeComando(string? entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada))
            return new ResultadoComandoHeroe(false, null, $"Escribe un comando. Ejemplo: {EjemploComando}");

        List<string> tokens = Tokenizar(entrada.Trim());
        if (tokens.Count == 0)
            return new ResultadoComandoHeroe(false, null, $"Escribe un comando. Ejemplo: {EjemploComando}");

        string primero = tokens[0].TrimStart('/').ToLowerInvariant();
        if (primero is "ayuda" or "help" or "?")
            return new ResultadoComandoHeroe(false, null, ObtenerAyudaComandos());

        int indice = primero is "crear" or "pj" or "nuevo" or "hero" ? 1 : 0;
        if (indice >= tokens.Count)
            return new ResultadoComandoHeroe(false, null, $"Falta la clase y el nombre. Ejemplo: {EjemploComando}");

        string clase = tokens[indice++];
        string? nombre = null;
        int? hp = null;
        int? atk = null;
        int? cura = null;
        double? mult = null;
        string? habilidad = null;

        for (int i = indice; i < tokens.Count; i++)
        {
            string tok = tokens[i];
            int eq = tok.IndexOf('=');
            if (eq > 0)
            {
                string clave = tok[..eq].Trim().ToLowerInvariant();
                string valor = tok[(eq + 1)..].Trim();

                switch (clave)
                {
                    case "nombre" or "name" when !string.IsNullOrWhiteSpace(valor):
                        nombre = valor;
                        break;
                    case "hp" or "vida" when int.TryParse(valor, out int vHp) && vHp > 0:
                        hp = vHp;
                        break;
                    case "atk" or "ataque" when int.TryParse(valor, out int vAtk) && vAtk > 0:
                        atk = vAtk;
                        break;
                    case "cura" or "heal" when int.TryParse(valor, out int vCura) && vCura >= 0:
                        cura = vCura;
                        break;
                    case "mult" when double.TryParse(valor, NumberStyles.Float, CultureInfo.InvariantCulture, out double vMult):
                        mult = vMult;
                        break;
                    case "hab" or "habilidad" or "skill" when !string.IsNullOrWhiteSpace(valor):
                        habilidad = valor;
                        break;
                }
            }
            else if (nombre is null)
            {
                nombre = tok;
            }
            else if (hp is null && int.TryParse(tok, out int posHp) && posHp > 0)
            {
                hp = posHp;
            }
            else if (atk is null && int.TryParse(tok, out int posAtk) && posAtk > 0)
            {
                atk = posAtk;
            }
        }

        string nombreFinal = string.IsNullOrWhiteSpace(nombre) ? "Uther" : nombre;
        string claseNorm = NormalizarClase(clase);

        Personaje heroe = claseNorm.ToLowerInvariant() switch
        {
            "guerrero" or "warrior" => new Guerrero(nombreFinal),
            "mago" or "mage" => new Mago(nombreFinal),
            "arquero" or "archer" => new Arquero(nombreFinal),
            _ => InstanciarSubclaseSiExiste(claseNorm, nombreFinal)
                 ?? CrearPersonalizado(claseNorm, nombreFinal, hp, atk, habilidad, mult, cura)
        };

        return new ResultadoComandoHeroe(true, heroe, $"✅ Creado {heroe.Nombre} ({heroe.ClaseHeroe}) por comando.");
    }

    public static Personaje? InstanciarSubclaseSiExiste(string clase, string nombre)
    {
        string buscada = NormalizarSinTildes(clase);
        foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] tipos;
            try { tipos = asm.GetTypes(); }
            catch { continue; }

            foreach (Type t in tipos)
            {
                if (t.IsAbstract || !typeof(Personaje).IsAssignableFrom(t) || t == typeof(HeroePersonalizado))
                    continue;

                if (!string.Equals(NormalizarSinTildes(t.Name), buscada, StringComparison.OrdinalIgnoreCase))
                    continue;

                ConstructorInfo? ctor = t.GetConstructor(new[] { typeof(string) });
                if (ctor is not null)
                    return (Personaje)ctor.Invoke(new object[] { nombre });
            }
        }

        return null;
    }

    public static void EquiparEquipoInicial(Personaje heroe)
    {
        Arma armaInicial = heroe switch
        {
            Guerrero => new Arma("Espada Corta", 4, Rareza.Comun, 15),
            Mago => new Arma("Báculo de Aprendiz", 4, Rareza.Comun, 15),
            Arquero => new Arma("Arco de Caza", 5, Rareza.Comun, 15),
            HeroePersonalizado hp when hp.ClaseHeroe.Contains("Palad", StringComparison.OrdinalIgnoreCase)
                => new Arma("Martillo Consagrado", 5, Rareza.Comun, 18),
            _ => new Arma("Daga Simple", 3, Rareza.Comun, 10)
        };

        heroe.EquiparArma(armaInicial);
        heroe.EquiparArmadura(new Armadura("Túnica de Viajero", 0.08, Rareza.Comun, 15));
        heroe.Inventario.Agregar(new Pocion("Poción Menor", 35, Rareza.Comun, 15));
        heroe.Inventario.Agregar(new Pocion("Poción Menor", 35, Rareza.Comun, 15));
    }

    private static HeroePersonalizado CrearPersonalizado(
        string clase,
        string nombre,
        int? hp,
        int? atk,
        string? habilidad,
        double? mult,
        int? cura)
    {
        bool esPaladin = NormalizarSinTildes(clase).Contains("paladin", StringComparison.OrdinalIgnoreCase);
        int vidaFinal = hp ?? (esPaladin ? 135 : 120);
        int atkFinal = atk ?? (esPaladin ? 15 : 14);
        int curaFinal = cura ?? (esPaladin ? 22 : 0);
        double multFinal = mult ?? (esPaladin ? 1.4 : 1.5);
        string? habFinal = habilidad ?? (esPaladin ? "Luz Sagrada (1.4x + 22 HP)" : null);

        return new HeroePersonalizado(nombre, clase, vidaFinal, atkFinal, habFinal, multFinal, curaFinal);
    }

    private static string NormalizarClase(string raw)
    {
        string limpio = raw.Trim();
        if (limpio.Length == 0)
            return "Paladin";

        return NormalizarSinTildes(limpio).ToLowerInvariant() switch
        {
            "paladin" => "Paladin",
            "guerrero" => "Guerrero",
            "mago" => "Mago",
            "arquero" => "Arquero",
            _ => char.ToUpperInvariant(limpio[0]) + limpio[1..]
        };
    }

    private static string NormalizarSinTildes(string texto)
        => texto.Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
                .Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U");

    private static List<string> Tokenizar(string texto)
    {
        var tokens = new List<string>();
        var actual = new System.Text.StringBuilder();
        bool enComillas = false;

        foreach (char c in texto)
        {
            if (c == '"')
            {
                enComillas = !enComillas;
                continue;
            }
            if (char.IsWhiteSpace(c) && !enComillas)
            {
                if (actual.Length > 0)
                {
                    tokens.Add(actual.ToString());
                    actual.Clear();
                }
            }
            else
            {
                actual.Append(c);
            }
        }

        if (actual.Length > 0)
            tokens.Add(actual.ToString());

        return tokens;
    }
}
