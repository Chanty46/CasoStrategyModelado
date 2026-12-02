using SimuladorArtesMarciales.Strategies;

namespace SimuladorArtesMarciales.Factories;

/// <summary>
/// Contrato de fábrica para crear e instanciar el catálogo de artes marciales.
/// </summary>
public interface IArteMarcialFactory
{
    /// <summary>Crea una nueva instancia de cada una de las 10 artes marciales.</summary>
    IReadOnlyList<ArteMarcial> CrearCatalogoCompleto();

    /// <summary>Crea una instancia concreta a partir de su nombre.</summary>
    ArteMarcial CrearPorNombre(string nombre);

    /// <summary>Asigna 3 artes marciales distintas elegidas aleatoriamente del catálogo de 10.</summary>
    IReadOnlyList<ArteMarcial> AsignarTresAleatorias(
        Random rng,
        IReadOnlyCollection<string>? conjuntoActualParaEvitar = null);
}
