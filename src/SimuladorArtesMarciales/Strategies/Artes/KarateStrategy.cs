using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Karate.</summary>
public sealed class KarateStrategy : ArteMarcial
{
    public KarateStrategy() : base(
        nombre: "Karate",
        rutaImagen: "Assets/ArtesMarciales/karate.png",
        colorAcento: "#DC2626",
        descripcion: "Arte marcial de golpes lineales de alta precisión y patadas penetrantes.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Mae Geri", 10, "Karate"),
            new CuracionDecorator(new GolpeBase("Yoko Geri", 5, "Karate"), 10),
            new GolpeBase("Mawashi Geri", 30, "Karate")
        })
    { }
}
