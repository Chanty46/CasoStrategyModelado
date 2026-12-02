namespace SimuladorArtesMarciales.Models;

/// <summary>
/// Componente base del patrón Decorator que representa un golpe de un arte marcial.
/// </summary>
public interface IGolpe
{
    /// <summary>Nombre técnico del golpe.</summary>
    string Nombre { get; }

    /// <summary>Daño base entre 5 y 50 puntos.</summary>
    int DanioBase { get; }

    /// <summary>Nombre del arte marcial al que pertenece el golpe.</summary>
    string ArteMarcialOrigen { get; }

    /// <summary>Indica si el golpe posee al menos un efecto especial decorado.</summary>
    bool TieneEfectoEspecial { get; }

    /// <summary>Descripción legible de los efectos especiales activos.</summary>
    string DescripcionEfecto { get; }

    /// <summary>Calcula el daño base, daño extra y curación del golpe.</summary>
    EfectoGolpeCalculado CalcularEfecto();
}
