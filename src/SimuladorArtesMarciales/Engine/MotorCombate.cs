using SimuladorArtesMarciales.Commands;
using SimuladorArtesMarciales.Factories;
using SimuladorArtesMarciales.Models;
using SimuladorArtesMarciales.Observers;

namespace SimuladorArtesMarciales.Engine;

/// <summary>
/// Motor central de simulación del combate. Coordina turnos, bitácoras en memoria,
/// comandos y notificaciones Observer.
/// </summary>
public sealed class MotorCombate : ISujetoCombate
{
    private readonly IArteMarcialFactory _factory;
    private readonly Random _rng;
    private readonly InvocadorCombate _invocador = new();
    private readonly List<ICombateObserver> _observadores = new();
    private readonly List<ResultadoAtaque> _bitacoraJ1 = new();
    private readonly List<ResultadoAtaque> _bitacoraJ2 = new();

    public MotorCombate(IArteMarcialFactory? factory = null, Random? rng = null)
    {
        _factory = factory ?? new ArteMarcialFactory();
        _rng = rng ?? Random.Shared;

        Jugador1 = new Jugador("Player 1", seleccionManual: true, _factory.AsignarTresAleatorias(_rng));
        Jugador2 = new Jugador("Player 2", seleccionManual: false, _factory.AsignarTresAleatorias(_rng));
    }

    public Jugador Jugador1 { get; }
    public Jugador Jugador2 { get; }
    public bool CombateTerminado => Jugador1.EstaDerrotado || Jugador2.EstaDerrotado;

    public Jugador? Ganador
    {
        get
        {
            if (Jugador1.EstaDerrotado && !Jugador2.EstaDerrotado) return Jugador2;
            if (Jugador2.EstaDerrotado && !Jugador1.EstaDerrotado) return Jugador1;
            if (Jugador1.EstaDerrotado && Jugador2.EstaDerrotado) return Jugador1;
            return null;
        }
    }

    public IReadOnlyList<ResultadoAtaque> BitacoraJugador1 => _bitacoraJ1.AsReadOnly();
    public IReadOnlyList<ResultadoAtaque> BitacoraJugador2 => _bitacoraJ2.AsReadOnly();
    public IReadOnlyList<ICombateCommand> HistorialComandos => _invocador.HistorialComandos;

    public void Suscribir(ICombateObserver observador)
    {
        ArgumentNullException.ThrowIfNull(observador);
        if (!_observadores.Contains(observador))
            _observadores.Add(observador);
    }

    public void Desuscribir(ICombateObserver observador)
    {
        _observadores.Remove(observador);
    }

    public void Notificar(EventoCombate evento)
    {
        foreach (var observador in _observadores.ToList())
        {
            observador.AlActualizarCombate(evento);
        }
    }

    /// <summary>
    /// Permite a Player 1 cambiar dinámicamente su arte marcial activa en tiempo de ejecución.
    /// </summary>
    public void SeleccionarArteJugador1(int indiceArte)
    {
        if (CombateTerminado) return;

        Jugador1.SeleccionarArtePorIndice(indiceArte);
        Notificar(new EventoCombate(
            TipoEventoCombate.EstrategiaCambiada,
            Jugador1,
            Jugador2,
            JugadorAfectado: Jugador1.Nombre));
    }

    /// <summary>
    /// Reasigna 3 nuevas artes marciales aleatorias para Player 1.
    /// </summary>
    public void ReasignarArtesJugador1()
    {
        if (CombateTerminado) return;

        _invocador.EjecutarComando(new ReasignarArtesCommand(Jugador1, _factory, _rng));
        Notificar(new EventoCombate(
            TipoEventoCombate.ArtesReasignadas,
            Jugador1,
            Jugador2,
            JugadorAfectado: Jugador1.Nombre));
    }

    /// <summary>
    /// Reasigna 3 nuevas artes marciales aleatorias para Player 2.
    /// </summary>
    public void ReasignarArtesJugador2()
    {
        if (CombateTerminado) return;

        _invocador.EjecutarComando(new ReasignarArtesCommand(Jugador2, _factory, _rng));
        Notificar(new EventoCombate(
            TipoEventoCombate.ArtesReasignadas,
            Jugador1,
            Jugador2,
            JugadorAfectado: Jugador2.Nombre));
    }

    /// <summary>
    /// Ejecuta un ataque de Player 1 contra Player 2 usando la estrategia activa de Player 1.
    /// </summary>
    public ResultadoAtaque? AtacarJugador1()
    {
        if (CombateTerminado) return null;

        int numero = _bitacoraJ1.Count + 1;
        var comando = new AtaqueManualCommand(Jugador1, Jugador2, numero, _rng);
        _invocador.EjecutarComando(comando);

        var resultado = comando.Resultado!;
        _bitacoraJ1.Add(resultado);

        Notificar(new EventoCombate(
            TipoEventoCombate.AtaqueEjecutado,
            Jugador1,
            Jugador2,
            UltimoAtaque: resultado,
            JugadorAfectado: Jugador1.Nombre));

        if (CombateTerminado)
        {
            Notificar(new EventoCombate(
                TipoEventoCombate.CombateFinalizado,
                Jugador1,
                Jugador2,
                UltimoAtaque: resultado,
                Ganador: Ganador));
        }

        return resultado;
    }

    /// <summary>
    /// Ejecuta un ataque de Player 2 contra Player 1 mezclando golpes de sus 3 artes asignadas.
    /// </summary>
    public ResultadoAtaque? AtacarJugador2()
    {
        if (CombateTerminado) return null;

        int numero = _bitacoraJ2.Count + 1;
        var comando = new AtaqueAleatorioCommand(Jugador2, Jugador1, numero, _rng);
        _invocador.EjecutarComando(comando);

        var resultado = comando.Resultado!;
        _bitacoraJ2.Add(resultado);

        Notificar(new EventoCombate(
            TipoEventoCombate.AtaqueEjecutado,
            Jugador1,
            Jugador2,
            UltimoAtaque: resultado,
            JugadorAfectado: Jugador2.Nombre));

        if (CombateTerminado)
        {
            Notificar(new EventoCombate(
                TipoEventoCombate.CombateFinalizado,
                Jugador1,
                Jugador2,
                UltimoAtaque: resultado,
                Ganador: Ganador));
        }

        return resultado;
    }

    /// <summary>
    /// Ejecuta una ronda de intercambio ("Atacarse"): Player 1 ataca y, si Player 2 sigue en pie,
    /// Player 2 responde con su ataque aleatorio.
    /// </summary>
    public void Atacarse()
    {
        if (CombateTerminado) return;

        AtacarJugador1();
        if (!CombateTerminado)
        {
            AtacarJugador2();
        }
    }

    /// <summary>
    /// Reinicia el combate en memoria: restaura 200 de vida, limpia bitácoras y reasigna artes.
    /// </summary>
    public void ReiniciarCombate()
    {
        Jugador1.ReiniciarVida();
        Jugador2.ReiniciarVida();
        Jugador1.AsignarArtes(_factory.AsignarTresAleatorias(_rng));
        Jugador2.AsignarArtes(_factory.AsignarTresAleatorias(_rng));

        _bitacoraJ1.Clear();
        _bitacoraJ2.Clear();
        _invocador.LimpiarHistorial();

        Notificar(new EventoCombate(
            TipoEventoCombate.JuegoReiniciado,
            Jugador1,
            Jugador2));
    }
}
