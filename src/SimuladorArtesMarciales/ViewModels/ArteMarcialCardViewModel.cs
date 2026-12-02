using SimuladorArtesMarciales.Models;
using SimuladorArtesMarciales.Strategies;

namespace SimuladorArtesMarciales.ViewModels;

/// <summary>
/// Modelo de vista para mostrar un golpe individual dentro de la tarjeta de arte marcial.
/// </summary>
public sealed record GolpeItemViewModel(
    string Nombre,
    int DanioBase,
    bool TieneEfectoEspecial,
    string EtiquetaEfecto)
{
    public static GolpeItemViewModel DesdeModelo(IGolpe golpe)
    {
        var efecto = golpe.CalcularEfecto();
        var partes = new List<string>();
        if (efecto.Curacion > 0) partes.Add($"+{efecto.Curacion} Vida");
        if (efecto.DanioExtra > 0) partes.Add($"+{efecto.DanioExtra} Crítico");

        return new GolpeItemViewModel(
            golpe.Nombre,
            golpe.DanioBase,
            golpe.TieneEfectoEspecial,
            string.Join(" | ", partes));
    }
}

/// <summary>
/// Modelo de vista para una tarjeta de arte marcial asignada a un jugador.
/// </summary>
public sealed class ArteMarcialCardViewModel
{
    public ArteMarcialCardViewModel(ArteMarcial estrategia, int indice, bool estaActiva)
    {
        Indice = indice;
        Nombre = estrategia.Nombre;
        RutaImagenPack = ConvertirAPackUri(estrategia.RutaImagen);
        ColorAcento = estrategia.ColorAcento;
        Descripcion = estrategia.Descripcion;
        EstaActiva = estaActiva;
        Golpes = estrategia.Golpes.Select(GolpeItemViewModel.DesdeModelo).ToList();
    }

    public int Indice { get; }
    public string Nombre { get; }
    public string RutaImagenPack { get; }
    public string ColorAcento { get; }
    public string Descripcion { get; }
    public bool EstaActiva { get; }
    public IReadOnlyList<GolpeItemViewModel> Golpes { get; }

    public static string ConvertirAPackUri(string rutaRelativa)
    {
        return $"pack://application:,,,/SimuladorArtesMarciales;component/{rutaRelativa.TrimStart('/')}";
    }
}

/// <summary>
/// Elemento visual de imagen de arte marcial usada en el último ataque.
/// </summary>
public sealed record ImagenAtaqueViewModel(string NombreArte, string RutaImagenPack);
