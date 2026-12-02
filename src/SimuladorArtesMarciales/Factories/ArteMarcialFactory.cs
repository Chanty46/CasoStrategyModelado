using SimuladorArtesMarciales.Strategies;
using SimuladorArtesMarciales.Strategies.Artes;

namespace SimuladorArtesMarciales.Factories;

/// <summary>
/// Fábrica concreta (Factory Method / Simple Factory) que centraliza la creación
/// de las 10 estrategias de artes marciales y la asignación aleatoria sin duplicados.
/// </summary>
public sealed class ArteMarcialFactory : IArteMarcialFactory
{
    private static readonly IReadOnlyList<Func<ArteMarcial>> Creadores =
    [
        () => new KarateStrategy(),
        () => new BoxingStrategy(),
        () => new CapoeiraStrategy(),
        () => new KungFuStrategy(),
        () => new JudoStrategy(),
        () => new TaekwondoStrategy(),
        () => new WushuStrategy(),
        () => new SumoStrategy(),
        () => new AikidoStrategy(),
        () => new SamboStrategy()
    ];

    public IReadOnlyList<ArteMarcial> CrearCatalogoCompleto()
    {
        return Creadores.Select(crear => crear()).ToList();
    }

    public ArteMarcial CrearPorNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("Debe indicar el nombre del arte marcial.", nameof(nombre));

        var encontrada = CrearCatalogoCompleto()
            .FirstOrDefault(a => a.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

        return encontrada ?? throw new KeyNotFoundException($"No existe el arte marcial '{nombre}'.");
    }

    public IReadOnlyList<ArteMarcial> AsignarTresAleatorias(
        Random rng,
        IReadOnlyCollection<string>? conjuntoActualParaEvitar = null)
    {
        ArgumentNullException.ThrowIfNull(rng);

        var setEvitar = conjuntoActualParaEvitar is { Count: 3 }
            ? new HashSet<string>(conjuntoActualParaEvitar, StringComparer.OrdinalIgnoreCase)
            : null;

        for (int intento = 0; intento < 10; intento++)
        {
            var indices = Enumerable.Range(0, Creadores.Count).ToList();
            for (int i = indices.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (indices[i], indices[j]) = (indices[j], indices[i]);
            }

            var seleccionadas = indices.Take(3).Select(i => Creadores[i]()).ToList();

            if (setEvitar is null || !seleccionadas.All(a => setEvitar.Contains(a.Nombre)))
            {
                return seleccionadas;
            }
        }

        return CrearCatalogoCompleto().Take(3).ToList();
    }
}
