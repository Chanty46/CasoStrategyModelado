using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Strategies;

/// <summary>
/// Estrategia abstracta del patrón Strategy que modela un Arte Marcial con 3 golpes únicos
/// y define el comportamiento de ejecución de combo de 3 a 6 golpes.
/// </summary>
public abstract class ArteMarcial
{
    public const int CantidadGolpesPorArte = 3;
    public const int MinGolpesCombo = 3;
    public const int MaxGolpesCombo = 6;

    protected ArteMarcial(
        string nombre,
        string rutaImagen,
        string colorAcento,
        string descripcion,
        IReadOnlyList<IGolpe> golpes)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del arte marcial es obligatorio.", nameof(nombre));
        if (golpes is null || golpes.Count != CantidadGolpesPorArte)
            throw new ArgumentException(
                $"Cada arte marcial debe tener exactamente {CantidadGolpesPorArte} golpes.",
                nameof(golpes));

        Nombre = nombre;
        RutaImagen = rutaImagen;
        ColorAcento = colorAcento;
        Descripcion = descripcion;
        Golpes = golpes;
    }

    /// <summary>Nombre oficial del arte marcial.</summary>
    public string Nombre { get; }

    /// <summary>Ruta relativa al recurso gráfico del arte marcial.</summary>
    public string RutaImagen { get; }

    /// <summary>Color hexadecimal representativo para la UI.</summary>
    public string ColorAcento { get; }

    /// <summary>Descripción breve del estilo de combate.</summary>
    public string Descripcion { get; }

    /// <summary>Lista inmutable de los 3 golpes que componen este arte marcial.</summary>
    public IReadOnlyList<IGolpe> Golpes { get; }

    /// <summary>
    /// Selecciona aleatoriamente uno de los 3 golpes de esta estrategia.
    /// </summary>
    public IGolpe SeleccionarGolpeAleatorio(Random rng)
    {
        ArgumentNullException.ThrowIfNull(rng);
        return Golpes[rng.Next(Golpes.Count)];
    }

    /// <summary>
    /// Ejecuta un combo aleatorio de 3 a 6 golpes pertenecientes únicamente a este arte marcial.
    /// </summary>
    public virtual ResultadoAtaque EjecutarAtaque(
        Jugador atacante,
        Jugador defensor,
        int numeroAtaque,
        Random rng)
    {
        ArgumentNullException.ThrowIfNull(atacante);
        ArgumentNullException.ThrowIfNull(defensor);
        ArgumentNullException.ThrowIfNull(rng);

        int cantidadGolpes = rng.Next(MinGolpesCombo, MaxGolpesCombo + 1);
        var golpesEjecutados = new List<GolpeEjecutado>(cantidadGolpes);

        int danioTotal = 0;
        int curacionTotal = 0;

        for (int i = 0; i < cantidadGolpes; i++)
        {
            var golpe = SeleccionarGolpeAleatorio(rng);
            var ejecutado = AplicarGolpeIndividual(golpe, atacante, defensor);
            golpesEjecutados.Add(ejecutado);
            danioTotal += ejecutado.DanioTotal;
            curacionTotal += ejecutado.CuracionAplicada;
        }

        return new ResultadoAtaque(
            numeroAtaque,
            atacante.Nombre,
            defensor.Nombre,
            golpesEjecutados,
            danioTotal,
            curacionTotal,
            atacante.VidaActual,
            defensor.VidaActual,
            esComboMixto: false);
    }

    /// <summary>
    /// Aplica un golpe individual calculando sus decoradores sobre atacante y defensor.
    /// </summary>
    public GolpeEjecutado AplicarGolpeIndividual(IGolpe golpe, Jugador atacante, Jugador defensor)
    {
        ArgumentNullException.ThrowIfNull(golpe);
        ArgumentNullException.ThrowIfNull(atacante);
        ArgumentNullException.ThrowIfNull(defensor);

        var efecto = golpe.CalcularEfecto();
        defensor.RecibirDanio(efecto.DanioTotal);

        int curacionReal = 0;
        if (efecto.Curacion > 0)
        {
            curacionReal = atacante.Curar(efecto.Curacion);
        }

        string? descripcion = golpe.TieneEfectoEspecial ? golpe.DescripcionEfecto : null;

        return new GolpeEjecutado(
            golpe,
            Nombre,
            RutaImagen,
            efecto.DanioBase,
            efecto.DanioExtra,
            curacionReal,
            descripcion);
    }
}
