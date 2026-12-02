using SimuladorArtesMarciales.Models;

namespace SimuladorArtesMarciales.Observers;

/// <summary>
/// Tipos de eventos emitidos por el motor de combate hacia los observadores.
/// </summary>
public enum TipoEventoCombate
{
    JuegoReiniciado,
    EstrategiaCambiada,
    ArtesReasignadas,
    AtaqueEjecutado,
    CombateFinalizado
}

/// <summary>
/// Carga útil inmutable enviada a los observadores cuando ocurre una transición en el combate.
/// </summary>
public sealed record EventoCombate(
    TipoEventoCombate Tipo,
    Jugador Jugador1,
    Jugador Jugador2,
    ResultadoAtaque? UltimoAtaque = null,
    Jugador? Ganador = null,
    string? JugadorAfectado = null);

/// <summary>
/// Interfaz Observer para reaccionar automáticamente a cambios de estado del combate.
/// </summary>
public interface ICombateObserver
{
    void AlActualizarCombate(EventoCombate evento);
}

/// <summary>
/// Interfaz Subject del patrón Observer.
/// </summary>
public interface ISujetoCombate
{
    void Suscribir(ICombateObserver observador);
    void Desuscribir(ICombateObserver observador);
    void Notificar(EventoCombate evento);
}
