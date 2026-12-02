namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Decorador abstracto del patrón Decorator para extender golpes con efectos especiales.
/// </summary>
public abstract class GolpeDecorator : IGolpe
{
    protected readonly IGolpe GolpeEnvuelto;

    protected GolpeDecorator(IGolpe golpeEnvuelto)
    {
        GolpeEnvuelto = golpeEnvuelto ?? throw new ArgumentNullException(nameof(golpeEnvuelto));
    }

    public virtual string Nombre => GolpeEnvuelto.Nombre;
    public virtual int DanioBase => GolpeEnvuelto.DanioBase;
    public virtual string ArteMarcialOrigen => GolpeEnvuelto.ArteMarcialOrigen;
    public virtual bool TieneEfectoEspecial => true;
    public abstract string DescripcionEfecto { get; }

    public virtual EfectoGolpeCalculado CalcularEfecto()
    {
        return GolpeEnvuelto.CalcularEfecto();
    }
}
