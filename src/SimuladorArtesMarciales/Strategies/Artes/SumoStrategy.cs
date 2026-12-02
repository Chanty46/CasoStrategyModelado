using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies.Artes;

/// <summary>Estrategia concreta: Sumo.</summary>
public sealed class SumoStrategy : ArteMarcial
{
    public SumoStrategy() : base(
        nombre: "Sumo",
        rutaImagen: "Assets/ArtesMarciales/sumo.png",
        colorAcento: "#D97706",
        descripcion: "Lucha tradicional japonesa de potencia bruta, empuje y estabilidad absoluta.",
        golpes: new IGolpe[]
        {
            new GolpeBase("Harite", 16, "Sumo"),
            new DanioExtraDecorator(new GolpeBase("Oshidashi", 26, "Sumo"), 8),
            new CuracionDecorator(new GolpeBase("Yorikiri", 18, "Sumo"), 12)
        })
    { }
}
