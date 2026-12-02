using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Aikido.</summary>
public sealed class AikidoStrategy : ArteMarcial
{
    public AikidoStrategy() : base(
        nombre: "Aikido",
        rutaImagen: "Assets/ArtesMarciales/aikido.png",
        colorAcento: "#0F766E",
        descripcion: "Arte defensivo que redirige la fuerza del oponente mediante llaves circulares.",
        golpes: new IGolpe[]
        {
            new CuracionDecorator(new GolpeBase("Iriminage", 14, "Aikido"), 10),
            new GolpeBase("Kotegaeshi", 22, "Aikido"),
            new DanioExtraDecorator(new GolpeBase("Shiho-Nage", 28, "Aikido"), 5)
        })
    { }
}
