namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Decorador concreto que otorga curación al atacante al ejecutar el golpe.
/// </summary>
public sealed class CuracionDecorator : GolpeDecorator
{
    public int PuntosCuracion { get; }

    public CuracionDecorator(IGolpe golpeEnvuelto, int puntosCuracion) : base(golpeEnvuelto)
    {
        if (puntosCuracion <= 0)
            throw new ArgumentOutOfRangeException(nameof(puntosCuracion), "La curación debe ser positiva.");

        PuntosCuracion = puntosCuracion;
    }

    public override string DescripcionEfecto
    {
        get
        {
            var previo = GolpeEnvuelto.DescripcionEfecto;
            var actual = $"aumenta la vida en {PuntosCuracion}";
            return string.IsNullOrWhiteSpace(previo) ? actual : $"{previo} y {actual}";
        }
    }

    public override EfectoGolpeCalculado CalcularEfecto()
    {
        var baseCalculado = base.CalcularEfecto();
        var detalles = new List<string>(baseCalculado.DetallesEfectos)
        {
            $"aumenta la vida en {PuntosCuracion}"
        };

        return new EfectoGolpeCalculado(
            baseCalculado.DanioBase,
            baseCalculado.DanioExtra,
            baseCalculado.Curacion + PuntosCuracion,
            detalles);
    }
}
