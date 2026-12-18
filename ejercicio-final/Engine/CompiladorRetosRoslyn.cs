using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RpgConsola.Data;
using RpgConsola.Interfaces;
using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Engine;

/// <summary>
/// Compila retos en memoria con Roslyn (Microsoft.CodeAnalysis.CSharp) de forma aislada
/// por personaje, validando comportamiento e inyectando delegados solo en esa instancia.
/// </summary>
public static class CompiladorRetosRoslyn
{
    private static readonly Lazy<IReadOnlyList<MetadataReference>> ReferenciasBase = new(ConstruirReferenciasBase);

    public static ResultadoValidacionReto CompilarProbarYActivar(
        Personaje heroe,
        string retoId,
        string codigoMetodo)
    {
        string envoltorio = ConstruirEnvoltorio(retoId, codigoMetodo);
        (Assembly? ensamblado, string? errorCompilacion) = CompilarEnMemoria(envoltorio);
        if (ensamblado is null)
            return new ResultadoValidacionReto(false, false, false, errorCompilacion ?? "Error de compilación.");

        try
        {
            (bool paso, string detalle) = ValidarYActivar(heroe, retoId, ensamblado, validarComportamiento: true);
            return new ResultadoValidacionReto(true, paso, paso, detalle);
        }
        catch (Exception ex)
        {
            Exception real = ex is TargetInvocationException tie && tie.InnerException is not null
                ? tie.InnerException
                : ex;
            return new ResultadoValidacionReto(true, false, false, $"Error al ejecutar la prueba: {real.Message}");
        }
    }

    public static void AplicarRetosGuardados(
        Personaje heroe,
        IReadOnlyDictionary<string, RetoGuardadoPersonaje> retosGuardados)
    {
        heroe.RetosActivos.Limpiar();
        heroe.Inventario.ObtenerPorTipoCustom = null;
        heroe.Inventario.ValorTotalCustom = null;

        foreach (var kv in retosGuardados)
        {
            if (!kv.Value.Completado)
                continue;

            string envoltorio = ConstruirEnvoltorio(kv.Key, kv.Value.CodigoCSharp);
            (Assembly? ensamblado, _) = CompilarEnMemoria(envoltorio);
            if (ensamblado is not null)
            {
                try
                {
                    ValidarYActivar(heroe, kv.Key, ensamblado, validarComportamiento: false);
                }
                catch
                {
                    // Si un código guardado no carga limpiamente, el personaje conserva el fallback base.
                }
            }
        }
    }

    private static (bool Paso, string Detalle) ValidarYActivar(
        Personaje heroe,
        string retoId,
        Assembly asm,
        bool validarComportamiento)
    {
        switch (retoId)
        {
            case "Reto1":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto1")!;
                if (validarComportamiento)
                {
                    dynamic prueba = Activator.CreateInstance(tipo)!;
                    prueba.Nivel = 1;
                    prueba.VidaMaxima = 130;
                    prueba.AtaqueBase = 16;
                    prueba.Vida = 90;
                    prueba.__Ejecutar();

                    if ((int)prueba.Nivel != 2 || (int)prueba.VidaMaxima != 150 || (int)prueba.AtaqueBase != 20 || (int)prueba.Vida != 150)
                    {
                        return (false,
                            $"Esperado: Nivel=2, VidaMaxima=150, AtaqueBase=20, Vida=150.\r\n" +
                            $"Obtenido: Nivel={prueba.Nivel}, VidaMaxima={prueba.VidaMaxima}, AtaqueBase={prueba.AtaqueBase}, Vida={prueba.Vida}.");
                    }
                }

                heroe.RetosActivos.SubirDeNivel = p =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.Nivel = p.Nivel;
                    inst.VidaMaxima = p.VidaMaxima;
                    inst.AtaqueBase = p.AtaqueBase;
                    inst.Vida = p.Vida;
                    inst.__Ejecutar();
                    p.AplicarSubidaNivelDesdeReto((int)inst.Nivel, (int)inst.VidaMaxima, (int)inst.AtaqueBase, (int)inst.Vida);
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto1");
                return (true, "✅ Reto 1 compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto2A":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto2A")!;
                if (validarComportamiento)
                {
                    dynamic p1 = Activator.CreateInstance(tipo)!;
                    p1.Nombre = "Elara";
                    p1.Mana = 60;
                    p1.ManaMaximo = 60;
                    p1.AtaqueTotal = 12;
                    var enemigo = new Enemigo("Objetivo", 200, 5, 10, 10);
                    (string Mensaje, int Danio) res1 = p1.UsarHabilidadEspecial(enemigo);

                    if ((int)p1.Mana != 40 || res1.Danio != 36 || !res1.Mensaje.Contains("BOLA DE FUEGO", StringComparison.OrdinalIgnoreCase))
                    {
                        return (false,
                            $"Con 60 maná y 12 ATK se esperaba Maná=40, Daño=36 y mensaje con 'BOLA DE FUEGO'.\r\n" +
                            $"Obtenido: Maná={p1.Mana}, Daño={res1.Danio}, Mensaje='{res1.Mensaje}'.");
                    }

                    dynamic pSinMana = Activator.CreateInstance(tipo)!;
                    pSinMana.Mana = 5;
                    pSinMana.ManaMaximo = 60;
                    pSinMana.AtaqueTotal = 12;
                    var res2 = ((string Mensaje, int Danio))pSinMana.UsarHabilidadEspecial(enemigo);
                    if ((int)pSinMana.Mana != 5 || res2.Danio != 12)
                        return (false, "Si Mana < 20 no debe restar maná y debe hacer ataque básico.");
                }

                heroe.RetosActivos.HabilidadMago = (mago, obj) =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.Nombre = mago.Nombre;
                    inst.Mana = mago.Mana;
                    inst.ManaMaximo = mago.ManaMaximo;
                    inst.AtaqueTotal = mago.AtaqueTotal;
                    inst._atacar = (Func<ICombate, int>)(o => mago.Atacar(o));
                    (string Mensaje, int Danio) res = inst.UsarHabilidadEspecial(obj);
                    mago.EstablecerManaDirecto((int)inst.Mana);
                    return res;
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto2A");
                return (true, "✅ Reto 2A compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto2B":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto2B")!;
                if (validarComportamiento)
                {
                    dynamic p = Activator.CreateInstance(tipo)!;
                    p.Nombre = "Robin";
                    p.ProbabilidadCritico = 0.60;
                    p.AtaqueTotal = 14;
                    var enemigo = new Enemigo("Objetivo", 500, 5, 10, 10);
                    int min = (int)Math.Round(14 * 1.3);
                    int max = (int)Math.Round(14 * 2.5);
                    (string Mensaje, int Danio) res = p.UsarHabilidadEspecial(enemigo);

                    if (res.Danio < min || res.Danio > max || res.Danio <= 14)
                    {
                        return (false,
                            $"Para AtaqueTotal=14 se esperaba daño en rango [{min}..{max}] (>14).\r\nObtenido: {res.Danio}.");
                    }
                }

                heroe.RetosActivos.HabilidadArquero = (arq, obj) =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.Nombre = arq.Nombre;
                    inst.ProbabilidadCritico = arq.ProbabilidadCritico;
                    inst.AtaqueTotal = arq.AtaqueTotal;
                    inst._atacar = (Func<ICombate, int>)(o => arq.Atacar(o));
                    return ((string Mensaje, int Danio))inst.UsarHabilidadEspecial(obj);
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto2B");
                return (true, "✅ Reto 2B compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto3":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto3")!;
                if (validarComportamiento)
                {
                    dynamic p = Activator.CreateInstance(tipo)!;
                    p.Nombre = "Poción Menor";
                    p.PuntosCuracion = 35;
                    var guerrero = new Guerrero("Prueba");
                    guerrero.RecibirDanio(54); // 50 daño real -> HP 80
                    string msg = p.Usar(guerrero);

                    if (guerrero.Vida != 115 || !msg.Contains("35"))
                        return (false, $"Esperado Vida=115 y mensaje con '35'. Obtenido Vida={guerrero.Vida}, Msg='{msg}'.");
                }

                heroe.RetosActivos.PocionUsar = (pocion, usuario) =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.Nombre = pocion.Nombre;
                    inst.PuntosCuracion = pocion.PuntosCuracion;
                    return (string)inst.Usar(usuario);
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto3");
                return (true, "✅ Reto 3 compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto4A":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto4A")!;
                if (validarComportamiento)
                {
                    dynamic p = Activator.CreateInstance(tipo)!;
                    var items = new List<Item>
                    {
                        new Arma("Espada", 5, Rareza.Comun, 20),
                        new Armadura("Escudo", 0.15, Rareza.Raro, 40),
                        new Pocion("Poción", 30, Rareza.Comun, 15)
                    };
                    p.__Cargar(items);
                    int nArmas = Enumerable.Count((IEnumerable<object>)p.__Ejecutar(typeof(Arma)));
                    int nArmaduras = Enumerable.Count((IEnumerable<object>)p.__Ejecutar(typeof(Armadura)));
                    int nUsables = Enumerable.Count((IEnumerable<object>)p.__Ejecutar(typeof(IUsable)));

                    if (nArmas != 1 || nArmaduras != 1 || nUsables != 1)
                        return (false, $"Se esperaba 1 Arma, 1 Armadura y 1 IUsable. Obtenido: {nArmas}/{nArmaduras}/{nUsables}.");
                }

                heroe.Inventario.ObtenerPorTipoCustom = (objetos, subtipo) =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.__Cargar(objetos);
                    return (IEnumerable<object>)inst.__Ejecutar(subtipo);
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto4A");
                return (true, "✅ Reto 4A compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto4B":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto4B")!;
                if (validarComportamiento)
                {
                    dynamic p = Activator.CreateInstance(tipo)!;
                    p.__Cargar(new Item[]
                    {
                        new Arma("Espada", 5, Rareza.Comun, 20),
                        new Armadura("Escudo", 0.15, Rareza.Raro, 40),
                        new Pocion("Poción", 30, Rareza.Comun, 15)
                    });
                    int total = (int)p.ValorTotal();
                    if (total != 75)
                        return (false, $"Esperado ValorTotal=75. Obtenido: {total}.");
                }

                heroe.Inventario.ValorTotalCustom = objetos =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.__Cargar(objetos);
                    return (int)inst.ValorTotal();
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto4B");
                return (true, "✅ Reto 4B compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto5":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto5")!;
                if (validarComportamiento)
                {
                    dynamic p = Activator.CreateInstance(tipo)!;
                    bool disparado = false;
                    p.EnemigoDerrotado += (Action<Personaje, Enemigo>)((_, _) => disparado = true);
                    bool retorno = (bool)p.__Ejecutar(new Guerrero("Prueba"), new Enemigo("Goblin", 10, 1, 1, 1));
                    if (!disparado || !retorno)
                        return (false, "El método debe invocar EnemigoDerrotado?.Invoke(heroe, enemigo); y devolver true.");
                }

                heroe.RetosActivos.NotificarEnemigoDerrotado = (h, e, eventoOriginal) =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    if (eventoOriginal is not null)
                        inst.EnemigoDerrotado += eventoOriginal;
                    inst.__Ejecutar(h, e);
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto5");
                return (true, "✅ Reto 5 compilado, validado y activado SOLO para este personaje.");
            }

            case "Reto6":
            {
                Type tipo = asm.GetType("SandboxRetos.PuenteReto6")!;
                if (validarComportamiento)
                {
                    dynamic p = Activator.CreateInstance(tipo)!;
                    p.__Inicializar(0.20);
                    bool ok1 = (bool)p.Mejorar(0.05);
                    bool malCero = (bool)p.Mejorar(0);
                    bool okTope = (bool)p.Mejorar(0.90);
                    bool malExtra = (bool)p.Mejorar(0.05);

                    if (!ok1 || malCero || !okTope || malExtra || Math.Abs((double)p.ReduccionPorcentaje - 0.75) > 0.0001)
                    {
                        return (false,
                            $"Fallo validando límites de Mejorar(): ok1={ok1}, malCero={malCero}, okTope={okTope}, malExtra={malExtra}, final={p.ReduccionPorcentaje}.");
                    }
                }

                heroe.RetosActivos.MejorarArmadura = (armadura, incremento) =>
                {
                    dynamic inst = Activator.CreateInstance(tipo)!;
                    inst.__Inicializar(armadura.ReduccionPorcentaje);
                    bool mejorada = (bool)inst.Mejorar(incremento);
                    if (mejorada)
                        armadura.EstablecerReduccionDesdeReto((double)inst.ReduccionPorcentaje);
                    return mejorada;
                };
                heroe.RetosActivos.RetosActivosIds.Add("Reto6");
                return (true, "✅ Reto 6 compilado, validado y activado SOLO para este personaje.");
            }

            default:
                return (false, $"Reto desconocido: {retoId}");
        }
    }

    private static string ConstruirEnvoltorio(string retoId, string codigoUsuario)
    {
        const string usings = """
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using RpgConsola.Interfaces;
            using RpgConsola.Items;
            using RpgConsola.Models;
            namespace SandboxRetos;
            """;

        return retoId switch
        {
            "Reto1" => $$"""
                {{usings}}
                public class PuenteReto1
                {
                    public int Nivel { get; set; }
                    public int VidaMaxima { get; set; }
                    public int AtaqueBase { get; set; }
                    public int Vida { get; set; }
                {{codigoUsuario}}
                    public void __Ejecutar() => SubirDeNivel();
                }
                """,
            "Reto2A" => $$"""
                {{usings}}
                public class BaseReto2A
                {
                    public string Nombre { get; set; } = "Mago";
                    public int Mana { get; set; }
                    public int ManaMaximo { get; set; }
                    public int AtaqueTotal { get; set; }
                    public Func<ICombate, int>? _atacar;
                    public int Atacar(ICombate objetivo) => _atacar?.Invoke(objetivo) ?? objetivo.RecibirDanio(AtaqueTotal);
                    public virtual (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo) => default;
                }
                public class PuenteReto2A : BaseReto2A
                {
                {{codigoUsuario}}
                }
                """,
            "Reto2B" => $$"""
                {{usings}}
                public class BaseReto2B
                {
                    protected static readonly Random _rng = new();
                    public string Nombre { get; set; } = "Arquero";
                    public double ProbabilidadCritico { get; set; } = 0.60;
                    public int AtaqueTotal { get; set; }
                    public Func<ICombate, int>? _atacar;
                    public int Atacar(ICombate objetivo) => _atacar?.Invoke(objetivo) ?? objetivo.RecibirDanio(AtaqueTotal);
                    public virtual (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo) => default;
                }
                public class PuenteReto2B : BaseReto2B
                {
                {{codigoUsuario}}
                }
                """,
            "Reto3" => $$"""
                {{usings}}
                public class PuenteReto3
                {
                    public string Nombre { get; set; } = "Poción";
                    public int PuntosCuracion { get; set; }
                {{codigoUsuario}}
                }
                """,
            "Reto4A" => $$"""
                {{usings}}
                public class PuenteReto4A
                {
                    private readonly List<Item> _objetos = new();
                    public void __Cargar(IEnumerable<Item> items) { _objetos.Clear(); _objetos.AddRange(items); }
                {{codigoUsuario}}
                    public IEnumerable<object> __Ejecutar(Type subtipo)
                    {
                        var metodo = typeof(PuenteReto4A).GetMethod(nameof(ObtenerPorTipo))!.MakeGenericMethod(subtipo);
                        var res = (System.Collections.IEnumerable)metodo.Invoke(this, null)!;
                        var lista = new List<object>();
                        foreach (var item in res)
                            if (item is not null) lista.Add(item);
                        return lista;
                    }
                }
                """,
            "Reto4B" => $$"""
                {{usings}}
                public class PuenteReto4B
                {
                    private readonly List<Item> _objetos = new();
                    public void __Cargar(IEnumerable<Item> items) { _objetos.Clear(); _objetos.AddRange(items); }
                {{codigoUsuario}}
                }
                """,
            "Reto5" => $$"""
                {{usings}}
                public class PuenteReto5
                {
                    public event Action<Personaje, Enemigo>? EnemigoDerrotado;
                    public bool __Ejecutar(Personaje heroe, Enemigo enemigo)
                    {
                {{codigoUsuario}}
                    }
                }
                """,
            "Reto6" => $$"""
                {{usings}}
                public class PuenteReto6
                {
                    public const double ReduccionMinima = 0.05;
                    public const double ReduccionMaxima = 0.75;
                    private double _reduccionPorcentaje;
                    public double ReduccionPorcentaje
                    {
                        get => _reduccionPorcentaje;
                        private set => _reduccionPorcentaje = Math.Clamp(value, ReduccionMinima, ReduccionMaxima);
                    }
                    public void __Inicializar(double valor) => _reduccionPorcentaje = Math.Clamp(valor, ReduccionMinima, ReduccionMaxima);
                {{codigoUsuario}}
                }
                """,
            _ => throw new ArgumentException($"Reto desconocido: {retoId}", nameof(retoId))
        };
    }

    private static (Assembly? Ensamblado, string? Error) CompilarEnMemoria(string codigoFuente)
    {
        SyntaxTree tree = CSharpSyntaxTree.ParseText(codigoFuente);
        var compilation = CSharpCompilation.Create(
            $"RetoDinamico_{Guid.NewGuid():N}",
            syntaxTrees: new[] { tree },
            references: ReferenciasBase.Value,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        using var ms = new MemoryStream();
        var emit = compilation.Emit(ms);
        if (!emit.Success)
        {
            string errores = string.Join(
                Environment.NewLine,
                emit.Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .Select(d => $"{d.Id}: {d.GetMessage()}"));
            return (null, errores);
        }

        ms.Position = 0;
        var contexto = new AssemblyLoadContext($"Ctx_{Guid.NewGuid():N}", isCollectible: true);
        return (contexto.LoadFromStream(ms), null);
    }

    private static IReadOnlyList<MetadataReference> ConstruirReferenciasBase()
    {
        // Asegura que ensamblados básicos de LINQ/Runtime estén cargados antes de recolectarlos
        _ = typeof(Enumerable).Assembly;
        _ = typeof(Personaje).Assembly;
        try { Assembly.Load("System.Runtime"); } catch { }
        try { Assembly.Load("System.Collections"); } catch { }

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
            .Select(a => a.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(ruta => (MetadataReference)MetadataReference.CreateFromFile(ruta))
            .ToList();
    }
}
