using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Sambo.</summary>
public sealed class SamboStrategy : ArteMarcial
{
    public SamboStrategy() : base(
        nombre: "Sambo",
        rutaImagen: "Assets/ArtesMarciales/sambo.png",
        colorAcento: "#BE123C",
        descripcion: "Sistema soviético de combate integral con barridos y llaves articulares.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Podsechka", 15, "Sambo"),
            new DanioExtraDecorator(new GolpeBase("Rychag Loktya", 34, "Sambo"), 6),
            new CuracionDecorator(new GolpeBase("Brosok Cherez Bedro", 20, "Sambo"), 8)
        })
    { }
}
