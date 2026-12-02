using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Boxing.</summary>
public sealed class BoxingStrategy : ArteMarcial
{
    public BoxingStrategy() : base(
        nombre: "Boxing",
        rutaImagen: "Assets/ArtesMarciales/boxing.png",
        colorAcento: "#2563EB",
        descripcion: "Combate de puños explosivos con combinaciones rápidas y ganchos letales.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Jab", 8, "Boxing"),
            new GolpeBase("Gancho", 15, "Boxing"),
            new DanioExtraDecorator(new GolpeBase("Uppercut", 40, "Boxing"), 5)
        })
    { }
}
