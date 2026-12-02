using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Capoeira.</summary>
public sealed class CapoeiraStrategy : ArteMarcial
{
    public CapoeiraStrategy() : base(
        nombre: "Capoeira",
        rutaImagen: "Assets/ArtesMarciales/capoeira.png",
        colorAcento: "#059669",
        descripcion: "Arte afrobrasileño acrobático basado en ritmo, esquivas y patadas circulares.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Armada", 8, "Capoeira"),
            new DanioExtraDecorator(new GolpeBase("Martillo", 28, "Capoeira"), 5),
            new CuracionDecorator(new GolpeBase("Ponteira", 13, "Capoeira"), 8)
        })
    { }
}
