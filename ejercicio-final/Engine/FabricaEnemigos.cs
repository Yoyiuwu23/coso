using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgConsola.Engine;

/// <summary>
/// Patrón Factory (Nivel 7): centraliza la creación de enemigos y botines según el avance.
/// </summary>
public static class FabricaEnemigos
{
    public static Enemigo CrearParaSala(int numeroSala)
    {
        return numeroSala switch
        {
            1 => new Enemigo(
                nombre: "Goblin Saqueador",
                vidaMaxima: 45,
                ataque: 10,
                recompensaXp: 35,
                recompensaOro: 20,
                estrategia: new EstrategiaAgresiva()),

            2 => new Enemigo(
                nombre: "Chamán Orco",
                vidaMaxima: 75,
                ataque: 14,
                recompensaXp: 55,
                recompensaOro: 35,
                estrategia: new EstrategiaTactica()),

            3 => new Enemigo(
                nombre: "Caballero Maldito",
                vidaMaxima: 110,
                ataque: 18,
                recompensaXp: 85,
                recompensaOro: 55,
                estrategia: new EstrategiaTactica()),

            _ => new Enemigo(
                nombre: $"Dragón de Ébano (Sala {numeroSala})",
                vidaMaxima: 145 + (numeroSala - 4) * 25,
                ataque: 22 + (numeroSala - 4) * 3,
                recompensaXp: 140,
                recompensaOro: 100,
                estrategia: new EstrategiaTactica())
        };
    }

    public static Item GenerarBotin(int numeroSala)
    {
        return numeroSala switch
        {
            1 => new Armadura("Armadura de Cuero", 0.12, Rareza.Comun, 25),
            2 => new Arma("Hoja de Acero Templado", 10, Rareza.Raro, 45),
            3 => new Armadura("Coraza Élfica", 0.28, Rareza.Epico, 75),
            _ => new Arma("Espada Matadragones", 18, Rareza.Legendario, 120)
        };
    }
}
