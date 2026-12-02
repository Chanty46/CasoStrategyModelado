using SimuladorArtesMarciales.Factories;
using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Commands;

/// <summary>
/// Interfaz del patrón Command para encapsular acciones de combate y registrarlas en memoria.
/// </summary>
public interface ICombateCommand
{
    DateTime MarcaTiempo { get; }
    string Descripcion { get; }
    ResultadoAtaque? Resultado { get; }
    void Ejecutar();
}

/// <summary>
/// Comando concreto para el ataque de Player 1 usando su estrategia seleccionada manualmente.
/// </summary>
public sealed class AtaqueManualCommand : ICombateCommand
{
    private readonly Jugador _atacante;
    private readonly Jugador _defensor;
    private readonly int _numeroAtaque;
    private readonly Random _rng;

    public AtaqueManualCommand(Jugador atacante, Jugador defensor, int numeroAtaque, Random rng)
    {
        _atacante = atacante;
        _defensor = defensor;
        _numeroAtaque = numeroAtaque;
        _rng = rng;
        MarcaTiempo = DateTime.Now;
    }

    public DateTime MarcaTiempo { get; }
    public ResultadoAtaque? Resultado { get; private set; }
    public string Descripcion => Resultado?.ResumenCombo ?? $"{_atacante.Nombre} prepara ataque manual";

    public void Ejecutar()
    {
        Resultado = _atacante.AtacarConEstrategiaActiva(_defensor, _numeroAtaque, _rng);
    }
}

/// <summary>
/// Comando concreto para el ataque de Player 2 mezclando golpes de sus 3 artes marciales.
/// </summary>
public sealed class AtaqueAleatorioCommand : ICombateCommand
{
    private readonly Jugador _atacante;
    private readonly Jugador _defensor;
    private readonly int _numeroAtaque;
    private readonly Random _rng;

    public AtaqueAleatorioCommand(Jugador atacante, Jugador defensor, int numeroAtaque, Random rng)
    {
        _atacante = atacante;
        _defensor = defensor;
        _numeroAtaque = numeroAtaque;
        _rng = rng;
        MarcaTiempo = DateTime.Now;
    }

    public DateTime MarcaTiempo { get; }
    public ResultadoAtaque? Resultado { get; private set; }
    public string Descripcion => Resultado?.ResumenCombo ?? $"{_atacante.Nombre} prepara ataque aleatorio";

    public void Ejecutar()
    {
        Resultado = _atacante.AtacarConComboAleatorioMixto(_defensor, _numeroAtaque, _rng);
    }
}

/// <summary>
/// Comando concreto para reasignar 3 nuevas artes marciales aleatorias a un jugador.
/// </summary>
public sealed class ReasignarArtesCommand : ICombateCommand
{
    private readonly Jugador _jugador;
    private readonly IArteMarcialFactory _factory;
    private readonly Random _rng;

    public ReasignarArtesCommand(Jugador jugador, IArteMarcialFactory factory, Random rng)
    {
        _jugador = jugador;
        _factory = factory;
        _rng = rng;
        MarcaTiempo = DateTime.Now;
    }

    public DateTime MarcaTiempo { get; }
    public ResultadoAtaque? Resultado => null;
    public string Descripcion => $"Reasignación de artes para {_jugador.Nombre}";

    public void Ejecutar()
    {
        var actuales = _jugador.ArtesAsignadas.Select(a => a.Nombre).ToList();
        var nuevas = _factory.AsignarTresAleatorias(_rng, actuales);
        _jugador.AsignarArtes(nuevas);
    }
}

/// <summary>
/// Invocador del patrón Command que ejecuta comandos y mantiene la bitácora estrictamente en memoria.
/// </summary>
public sealed class InvocadorCombate
{
    private readonly List<ICombateCommand> _historialComandos = new();

    public IReadOnlyList<ICombateCommand> HistorialComandos => _historialComandos.AsReadOnly();

    public void EjecutarComando(ICombateCommand comando)
    {
        ArgumentNullException.ThrowIfNull(comando);
        comando.Ejecutar();
        _historialComandos.Add(comando);
    }

    public void LimpiarHistorial()
    {
        _historialComandos.Clear();
    }
}
