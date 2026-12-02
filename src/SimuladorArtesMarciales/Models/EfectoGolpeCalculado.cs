namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Resultado calculado del impacto de un golpe después de aplicar todos sus decoradores.
/// </summary>
public sealed record EfectoGolpeCalculado(
    int DanioBase,
    int DanioExtra,
    int Curacion,
    IReadOnlyList<string> DetallesEfectos)
{
    /// <summary>
    /// Daño total que recibirá el oponente (daño base + daño adicional).
    /// </summary>
    public int DanioTotal => DanioBase + DanioExtra;
}
