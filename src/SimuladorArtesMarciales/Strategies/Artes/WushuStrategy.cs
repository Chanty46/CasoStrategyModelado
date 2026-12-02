using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Wushu.</summary>
public sealed class WushuStrategy : ArteMarcial
{
    public WushuStrategy() : base(
        nombre: "Wushu",
        rutaImagen: "Assets/ArtesMarciales/wushu.png",
        colorAcento: "#A21CAF",
        descripcion: "Expresión marcial fluida de barridos rápidos y encadenamientos aéreos.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Tan Tui", 9, "Wushu"),
            new CuracionDecorator(new GolpeBase("Xuan Feng Jiao", 20, "Wushu"), 10),
            new DanioExtraDecorator(new GolpeBase("Lian Huan Tui", 32, "Wushu"), 6)
        })
    { }
}
