namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Implementación concreta base de <see cref="IGolpe"/> sin efectos especiales adicionales.
/// </summary>
public sealed class GolpeBase : IGolpe
{
    public const int DanioMinimo = 5;
    public const int DanioMaximo = 50;

    public GolpeBase(string nombre, int danioBase, string arteMarcialOrigen)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del golpe no puede estar vacío.", nameof(nombre));

        if (danioBase < DanioMinimo || danioBase > DanioMaximo)
            throw new ArgumentOutOfRangeException(
                nameof(danioBase),
                $"El daño base debe estar entre {DanioMinimo} y {DanioMaximo}. Valor recibido: {danioBase}");

        Nombre = nombre;
        DanioBase = danioBase;
        ArteMarcialOrigen = arteMarcialOrigen;
    }

    public string Nombre { get; }
    public int DanioBase { get; }
    public string ArteMarcialOrigen { get; }
    public bool TieneEfectoEspecial => false;
    public string DescripcionEfecto => string.Empty;

    public EfectoGolpeCalculado CalcularEfecto()
    {
        return new EfectoGolpeCalculado(DanioBase, 0, 0, Array.Empty<string>());
    }
}
