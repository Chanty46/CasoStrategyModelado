namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Decorador concreto que inflige daño adicional (crítico) al oponente.
/// </summary>
public sealed class DanioExtraDecorator : GolpeDecorator
{
    public int DanioAdicional { get; }

    public DanioExtraDecorator(IGolpe golpeEnvuelto, int danioAdicional) : base(golpeEnvuelto)
    {
        if (danioAdicional <= 0)
            throw new ArgumentOutOfRangeException(nameof(danioAdicional), "El daño adicional debe ser positivo.");

        DanioAdicional = danioAdicional;
    }

    public override string DescripcionEfecto
    {
        get
        {
            var previo = GolpeEnvuelto.DescripcionEfecto;
            var actual = $"reduce en {DanioAdicional} más al enemigo";
            return string.IsNullOrWhiteSpace(previo) ? actual : $"{previo} y {actual}";
        }
    }

    public override EfectoGolpeCalculado CalcularEfecto()
    {
        var baseCalculado = base.CalcularEfecto();
        var detalles = new List<string>(baseCalculado.DetallesEfectos)
        {
            $"reduce en {DanioAdicional} más al enemigo"
        };

        return new EfectoGolpeCalculado(
            baseCalculado.DanioBase,
            baseCalculado.DanioExtra + DanioAdicional,
            baseCalculado.Curacion,
            detalles);
    }
}
