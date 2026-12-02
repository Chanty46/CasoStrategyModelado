using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Kung Fu.</summary>
public sealed class KungFuStrategy : ArteMarcial
{
    public KungFuStrategy() : base(
        nombre: "Kung Fu",
        rutaImagen: "Assets/ArtesMarciales/kungfu.png",
        colorAcento: "#EA580C",
        descripcion: "Disciplina milenaria china que combina energía interna y golpes fulminantes.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Ch'ien", 10, "Kung Fu"),
            new GolpeBase("Kuan Tsu", 11, "Kung Fu"),
            new DanioExtraDecorator(
                new CuracionDecorator(new GolpeBase("Pei Tsu", 22, "Kung Fu"), 10),
                5)
        })
    { }
}
