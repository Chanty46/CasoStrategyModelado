using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Judo.</summary>
public sealed class JudoStrategy : ArteMarcial
{
    public JudoStrategy() : base(
        nombre: "Judo",
        rutaImagen: "Assets/ArtesMarciales/judo.png",
        colorAcento: "#0D9488",
        descripcion: "Camino de la suavidad enfocado en desequilibrios, proyecciones y derribos.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Tai-Otoshi", 8, "Judo"),
            new CuracionDecorator(new GolpeBase("Koshi-Guruma", 14, "Judo"), 8),
            new DanioExtraDecorator(new GolpeBase("Osoto-Gari", 25, "Judo"), 5)
        })
    { }
}
