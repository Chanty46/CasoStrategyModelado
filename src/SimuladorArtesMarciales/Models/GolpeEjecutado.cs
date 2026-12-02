namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Registro en memoria de un golpe individual ejecutado dentro de un combo.
/// </summary>
public sealed record GolpeEjecutado(
    IGolpe Golpe,
    string ArteMarcial,
    string RutaImagen,
    int DanioBase,
    int DanioExtra,
    int CuracionAplicada,
    string? DescripcionEfectoEspecial)
{
    /// <summary>
    /// Daño total aplicado al oponente por este golpe.
    /// </summary>
    public int DanioTotal => DanioBase + DanioExtra;
}
