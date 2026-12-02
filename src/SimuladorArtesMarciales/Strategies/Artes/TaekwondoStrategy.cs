using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Taekwondo.</summary>
public sealed class TaekwondoStrategy : ArteMarcial
{
    public TaekwondoStrategy() : base(
        nombre: "Taekwondo",
        rutaImagen: "Assets/ArtesMarciales/taekwondo.png",
        colorAcento: "#4F46E5",
        descripcion: "Arte coreano célebre por sus patadas veloces, altas y acrobáticas.",
        golpes: new IGolpe[]
        {
            new CuracionDecorator(new GolpeBase("Ap Chagi", 12, "Taekwondo"), 7),
            new DanioExtraDecorator(new GolpeBase("Dollyo Chagi", 24, "Taekwondo"), 6),
            new GolpeBase("Dwit Chagi", 35, "Taekwondo")
        })
    { }
}
