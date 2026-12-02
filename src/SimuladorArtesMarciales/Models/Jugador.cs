using SimuladorArtesMarciales.Strategies;

namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Clase Context del patrón Strategy. Representa a un combatiente con 200 puntos de vida,
/// 3 artes marciales asignadas y una estrategia activa intercambiable en tiempo de ejecución.
/// </summary>
public sealed class Jugador
{
    public const int VidaMaxima = 200;
    public const int CantidadArtesRequeridas = 3;

    private readonly List<ArteMarcial> _artesAsignadas = new(CantidadArtesRequeridas);

    public Jugador(string nombre, bool seleccionManual, IReadOnlyList<ArteMarcial> artesIniciales)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del jugador es obligatorio.", nameof(nombre));

        Nombre = nombre;
        SeleccionManual = seleccionManual;
        VidaActual = VidaMaxima;
        AsignarArtes(artesIniciales);
    }

    public string Nombre { get; }
    public bool SeleccionManual { get; }
    public int VidaActual { get; private set; }
    public bool EstaDerrotado => VidaActual <= 0;

    /// <summary>Las 3 artes marciales actualmente asignadas al jugador.</summary>
    public IReadOnlyList<ArteMarcial> ArtesAsignadas => _artesAsignadas.AsReadOnly();

    /// <summary>Estrategia actualmente seleccionada para ejecutar ataques.</summary>
    public ArteMarcial ArteMarcialActiva { get; private set; } = null!;

    /// <summary>
    /// Reemplaza las 3 artes marciales asignadas al jugador y activa la primera por defecto.
    /// </summary>
    public void AsignarArtes(IReadOnlyList<ArteMarcial> nuevasArtes)
    {
        if (nuevasArtes is null || nuevasArtes.Count != CantidadArtesRequeridas)
            throw new ArgumentException(
                $"El jugador debe recibir exactamente {CantidadArtesRequeridas} artes marciales.",
                nameof(nuevasArtes));

        var nombresUnicos = nuevasArtes.Select(a => a.Nombre).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        if (nombresUnicos != CantidadArtesRequeridas)
            throw new ArgumentException("Las 3 artes marciales asignadas no pueden repetirse.", nameof(nuevasArtes));

        _artesAsignadas.Clear();
        _artesAsignadas.AddRange(nuevasArtes);
        ArteMarcialActiva = _artesAsignadas[0];
    }

    /// <summary>
    /// Cambia dinámicamente la estrategia activa del jugador en tiempo de ejecución.
    /// </summary>
    public void CambiarArteMarcialActiva(ArteMarcial estrategia)
    {
        ArgumentNullException.ThrowIfNull(estrategia);

        if (!_artesAsignadas.Any(a => a.Nombre.Equals(estrategia.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException(
                $"El jugador {Nombre} no tiene asignada el arte marcial '{estrategia.Nombre}'.");

        ArteMarcialActiva = estrategia;
    }

    /// <summary>
    /// Selecciona la estrategia activa por índice (0, 1 o 2).
    /// </summary>
    public void SeleccionarArtePorIndice(int indice)
    {
        if (indice < 0 || indice >= _artesAsignadas.Count)
            throw new ArgumentOutOfRangeException(nameof(indice));

        ArteMarcialActiva = _artesAsignadas[indice];
    }

    /// <summary>
    /// Ejecuta un ataque usando la estrategia activa (mecánica manual de Player 1:
    /// 3 a 6 golpes aleatorios de una sola arte marcial seleccionada).
    /// </summary>
    public ResultadoAtaque AtacarConEstrategiaActiva(Jugador oponente, int numeroAtaque, Random rng)
    {
        ArgumentNullException.ThrowIfNull(oponente);
        ArgumentNullException.ThrowIfNull(rng);

        return ArteMarcialActiva.EjecutarAtaque(this, oponente, numeroAtaque, rng);
    }

    /// <summary>
    /// Ejecuta un ataque totalmente aleatorio mezclando golpes de cualquiera de las 3 artes marciales
    /// asignadas al jugador (mecánica de Player 2).
    /// </summary>
    public ResultadoAtaque AtacarConComboAleatorioMixto(Jugador oponente, int numeroAtaque, Random rng)
    {
        ArgumentNullException.ThrowIfNull(oponente);
        ArgumentNullException.ThrowIfNull(rng);

        int cantidadGolpes = rng.Next(ArteMarcial.MinGolpesCombo, ArteMarcial.MaxGolpesCombo + 1);
        var golpesEjecutados = new List<GolpeEjecutado>(cantidadGolpes);

        int danioTotal = 0;
        int curacionTotal = 0;

        for (int i = 0; i < cantidadGolpes; i++)
        {
            var estrategiaElegida = _artesAsignadas[rng.Next(_artesAsignadas.Count)];
            ArteMarcialActiva = estrategiaElegida;
            var golpe = estrategiaElegida.SeleccionarGolpeAleatorio(rng);
            var ejecutado = estrategiaElegida.AplicarGolpeIndividual(golpe, this, oponente);

            golpesEjecutados.Add(ejecutado);
            danioTotal += ejecutado.DanioTotal;
            curacionTotal += ejecutado.CuracionAplicada;
        }

        return new ResultadoAtaque(
            numeroAtaque,
            Nombre,
            oponente.Nombre,
            golpesEjecutados,
            danioTotal,
            curacionTotal,
            VidaActual,
            oponente.VidaActual,
            esComboMixto: true);
    }

    /// <summary>
    /// Descuenta puntos de vida al jugador cuando recibe un impacto.
    /// </summary>
    public void RecibirDanio(int cantidad)
    {
        if (cantidad < 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        VidaActual -= cantidad;
    }

    /// <summary>
    /// Aumenta la vida del jugador sin exceder el tope máximo de 200 puntos.
    /// </summary>
    public int Curar(int cantidad)
    {
        if (cantidad <= 0 || EstaDerrotado)
            return 0;

        int vidaPrevia = VidaActual;
        VidaActual = Math.Min(VidaMaxima, VidaActual + cantidad);
        return VidaActual - vidaPrevia;
    }

    /// <summary>
    /// Restaura la vida inicial del jugador a 200 puntos para una nueva partida.
    /// </summary>
    public void ReiniciarVida()
    {
        VidaActual = VidaMaxima;
    }
}
