namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Resultado completo de un ataque (combo de 3 a 6 golpes) almacenado en memoria para la bitácora.
/// </summary>
public sealed class ResultadoAtaque
{
    public ResultadoAtaque(
        int numeroAtaque,
        string nombreAtacante,
        string nombreDefensor,
        IReadOnlyList<GolpeEjecutado> golpes,
        int danioTotalInfligido,
        int curacionTotalAtacante,
        int vidaRestanteAtacante,
        int vidaRestanteDefensor,
        bool esComboMixto)
    {
        NumeroAtaque = numeroAtaque;
        NombreAtacante = nombreAtacante;
        NombreDefensor = nombreDefensor;
        Golpes = golpes;
        DanioTotalInfligido = danioTotalInfligido;
        CuracionTotalAtacante = curacionTotalAtacante;
        VidaRestanteAtacante = vidaRestanteAtacante;
        VidaRestanteDefensor = vidaRestanteDefensor;
        EsComboMixto = esComboMixto;

        ArtesMarcialesUsadas = golpes
            .Select(g => g.ArteMarcial)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        RutasImagenesUsadas = golpes
            .Select(g => g.RutaImagen)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        MensajesEfectosEspeciales = golpes
            .Where(g => !string.IsNullOrWhiteSpace(g.DescripcionEfectoEspecial))
            .Select(g => $"El {g.Golpe.Nombre} {g.DescripcionEfectoEspecial}")
            .ToList();

        ResumenCombo = ConstruirResumen();
    }

    public int NumeroAtaque { get; }
    public string NombreAtacante { get; }
    public string NombreDefensor { get; }
    public IReadOnlyList<GolpeEjecutado> Golpes { get; }
    public IReadOnlyList<string> ArtesMarcialesUsadas { get; }
    public IReadOnlyList<string> RutasImagenesUsadas { get; }
    public int DanioTotalInfligido { get; }
    public int CuracionTotalAtacante { get; }
    public int VidaRestanteAtacante { get; }
    public int VidaRestanteDefensor { get; }
    public bool EsComboMixto { get; }
    public IReadOnlyList<string> MensajesEfectosEspeciales { get; }
    public string ResumenCombo { get; }

    private string ConstruirResumen()
    {
        if (!EsComboMixto && ArtesMarcialesUsadas.Count == 1)
        {
            var nombresGolpes = string.Join(", ", Golpes.Select(g => g.Golpe.Nombre));
            return $"{NumeroAtaque}. {ArtesMarcialesUsadas[0]}: {nombresGolpes}  >  {DanioTotalInfligido}";
        }

        var secuenciaMixta = string.Join(" + ", Golpes.Select(g => $"{g.ArteMarcial} {g.Golpe.Nombre}"));
        return $"{NumeroAtaque}. {secuenciaMixta}  >  {DanioTotalInfligido}";
    }
}
