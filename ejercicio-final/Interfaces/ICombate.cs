namespace RpgConsola.Interfaces;

/// <summary>
/// Contrato para cualquier entidad capaz de participar en un combate.
/// </summary>
public interface ICombate
{
    string Nombre { get; }
    int Vida { get; }
    int VidaMaxima { get; }
    bool EstaVivo { get; }

    int Atacar(ICombate objetivo);
    int RecibirDanio(int cantidad);
}
