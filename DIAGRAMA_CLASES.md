# Diagrama de Clases UML — Simulador de Combate de Artes Marciales

Este documento presenta el diagrama de clases completo del sistema implementado en C# (.NET 10 / WPF), tanto en formato **Mermaid** (renderizable directamente en GitHub / VS Code / Markdown) como en **PlantUML** (ver también [DIAGRAMA_CLASES.puml](DIAGRAMA_CLASES.puml)).

---

## 1. Diagrama de Clases en Mermaid

```mermaid
classDiagram
    direction TB

    class IGolpe {
        <<interface>>
        +string Nombre
        +int DanioBase
        +string ArteMarcialOrigen
        +bool TieneEfectoEspecial
        +string DescripcionEfecto
        +CalcularEfecto() EfectoGolpeCalculado
    }

    class EfectoGolpeCalculado {
        <<record>>
        +int DanioBase
        +int DanioExtra
        +int Curacion
        +IReadOnlyList~string~ DetallesEfectos
        +int DanioTotal
    }

    class GolpeBase {
        +int DanioMinimo
        +int DanioMaximo
        +string Nombre
        +int DanioBase
        +string ArteMarcialOrigen
        +bool TieneEfectoEspecial
        +string DescripcionEfecto
        +CalcularEfecto() EfectoGolpeCalculado
    }

    class GolpeDecorator {
        <<abstract>>
        #IGolpe GolpeEnvuelto
        +string Nombre
        +int DanioBase
        +string ArteMarcialOrigen
        +bool TieneEfectoEspecial
        +string DescripcionEfecto*
        +CalcularEfecto() EfectoGolpeCalculado
    }

    class CuracionDecorator {
        +int PuntosCuracion
        +string DescripcionEfecto
        +CalcularEfecto() EfectoGolpeCalculado
    }

    class DanioExtraDecorator {
        +int DanioAdicional
        +string DescripcionEfecto
        +CalcularEfecto() EfectoGolpeCalculado
    }

    class GolpeEjecutado {
        <<record>>
        +IGolpe Golpe
        +string ArteMarcial
        +string RutaImagen
        +int DanioBase
        +int DanioExtra
        +int CuracionAplicada
        +string? DescripcionEfectoEspecial
        +int DanioTotal
    }

    class ResultadoAtaque {
        +int NumeroAtaque
        +string NombreAtacante
        +string NombreDefensor
        +IReadOnlyList~GolpeEjecutado~ Golpes
        +IReadOnlyList~string~ ArtesMarcialesUsadas
        +IReadOnlyList~string~ RutasImagenesUsadas
        +int DanioTotalInfligido
        +int CuracionTotalAtacante
        +int VidaRestanteAtacante
        +int VidaRestanteDefensor
        +bool EsComboMixto
        +IReadOnlyList~string~ MensajesEfectosEspeciales
        +string ResumenCombo
    }

    class Jugador {
        +int VidaMaxima
        +int CantidadArtesRequeridas
        -List~ArteMarcial~ _artesAsignadas
        +string Nombre
        +bool SeleccionManual
        +int VidaActual
        +bool EstaDerrotado
        +IReadOnlyList~ArteMarcial~ ArtesAsignadas
        +ArteMarcial ArteMarcialActiva
        +AsignarArtes(IReadOnlyList~ArteMarcial~ nuevasArtes) void
        +CambiarArteMarcialActiva(ArteMarcial estrategia) void
        +SeleccionarArtePorIndice(int indice) void
        +AtacarConEstrategiaActiva(Jugador oponente, int numeroAtaque, Random rng) ResultadoAtaque
        +AtacarConComboAleatorioMixto(Jugador oponente, int numeroAtaque, Random rng) ResultadoAtaque
        +RecibirDanio(int cantidad) void
        +Curar(int cantidad) int
        +ReiniciarVida() void
    }

    class ArteMarcial {
        <<abstract>>
        +int CantidadGolpesPorArte
        +int MinGolpesCombo
        +int MaxGolpesCombo
        +string Nombre
        +string RutaImagen
        +string ColorAcento
        +string Descripcion
        +IReadOnlyList~IGolpe~ Golpes
        +SeleccionarGolpeAleatorio(Random rng) IGolpe
        +EjecutarAtaque(Jugador atacante, Jugador defensor, int numeroAtaque, Random rng) ResultadoAtaque
        +AplicarGolpeIndividual(IGolpe golpe, Jugador atacante, Jugador defensor) GolpeEjecutado
    }

    class KarateStrategy
    class BoxingStrategy
    class CapoeiraStrategy
    class KungFuStrategy
    class JudoStrategy
    class TaekwondoStrategy
    class WushuStrategy
    class SumoStrategy
    class AikidoStrategy
    class SamboStrategy

    class IArteMarcialFactory {
        <<interface>>
        +CrearCatalogoCompleto() IReadOnlyList~ArteMarcial~
        +CrearPorNombre(string nombre) ArteMarcial
        +AsignarTresAleatorias(Random rng, IReadOnlyCollection~string~? conjuntoActualParaEvitar) IReadOnlyList~ArteMarcial~
    }

    class ArteMarcialFactory {
        -IReadOnlyList~Func~ArteMarcial~~ Creadores
        +CrearCatalogoCompleto() IReadOnlyList~ArteMarcial~
        +CrearPorNombre(string nombre) ArteMarcial
        +AsignarTresAleatorias(Random rng, IReadOnlyCollection~string~? conjuntoActualParaEvitar) IReadOnlyList~ArteMarcial~
    }

    class ICombateCommand {
        <<interface>>
        +DateTime MarcaTiempo
        +string Descripcion
        +ResultadoAtaque? Resultado
        +Ejecutar() void
    }

    class AtaqueManualCommand {
        +Ejecutar() void
    }

    class AtaqueAleatorioCommand {
        +Ejecutar() void
    }

    class ReasignarArtesCommand {
        +Ejecutar() void
    }

    class InvocadorCombate {
        -List~ICombateCommand~ _historialComandos
        +IReadOnlyList~ICombateCommand~ HistorialComandos
        +EjecutarComando(ICombateCommand comando) void
        +LimpiarHistorial() void
    }

    class TipoEventoCombate {
        <<enumeration>>
        JuegoReiniciado
        EstrategiaCambiada
        ArtesReasignadas
        AtaqueEjecutado
        CombateFinalizado
    }

    class EventoCombate {
        <<record>>
        +TipoEventoCombate Tipo
        +Jugador Jugador1
        +Jugador Jugador2
        +ResultadoAtaque? UltimoAtaque
        +Jugador? Ganador
        +string? JugadorAfectado
    }

    class ICombateObserver {
        <<interface>>
        +AlActualizarCombate(EventoCombate evento) void
    }

    class ISujetoCombate {
        <<interface>>
        +Suscribir(ICombateObserver observador) void
        +Desuscribir(ICombateObserver observador) void
        +Notificar(EventoCombate evento) void
    }

    class MotorCombate {
        -IArteMarcialFactory _factory
        -Random _rng
        -InvocadorCombate _invocador
        -List~ICombateObserver~ _observadores
        -List~ResultadoAtaque~ _bitacoraJ1
        -List~ResultadoAtaque~ _bitacoraJ2
        +Jugador Jugador1
        +Jugador Jugador2
        +bool CombateTerminado
        +Jugador? Ganador
        +IReadOnlyList~ResultadoAtaque~ BitacoraJugador1
        +IReadOnlyList~ResultadoAtaque~ BitacoraJugador2
        +SeleccionarArteJugador1(int indiceArte) void
        +ReasignarArtesJugador1() void
        +ReasignarArtesJugador2() void
        +AtacarJugador1() ResultadoAtaque?
        +AtacarJugador2() ResultadoAtaque?
        +Atacarse() void
        +ReiniciarCombate() void
    }

    class MainViewModel {
        -MotorCombate _motor
        -IArteMarcialFactory _factory
        +ObservableCollection~ArteMarcialCardViewModel~ ArtesJ1
        +ObservableCollection~ArteMarcialCardViewModel~ ArtesJ2
        +ObservableCollection~string~ BitacoraGolpesJ1
        +ObservableCollection~string~ BitacoraGolpesJ2
        +ObservableCollection~string~ BitacoraEfectosJ1
        +ObservableCollection~string~ BitacoraEfectosJ2
        +AlActualizarCombate(EventoCombate evento) void
    }

    class MainWindow
    class CatalogoWindow

    GolpeBase ..|> IGolpe
    GolpeDecorator ..|> IGolpe
    GolpeDecorator o--> "1" IGolpe
    CuracionDecorator --|> GolpeDecorator
    DanioExtraDecorator --|> GolpeDecorator
    IGolpe ..> EfectoGolpeCalculado

    ArteMarcial *-- "3" IGolpe
    Jugador o--> "3" ArteMarcial : artesAsignadas
    Jugador --> "1" ArteMarcial : arteMarcialActiva

    KarateStrategy --|> ArteMarcial
    BoxingStrategy --|> ArteMarcial
    CapoeiraStrategy --|> ArteMarcial
    KungFuStrategy --|> ArteMarcial
    JudoStrategy --|> ArteMarcial
    TaekwondoStrategy --|> ArteMarcial
    WushuStrategy --|> ArteMarcial
    SumoStrategy --|> ArteMarcial
    AikidoStrategy --|> ArteMarcial
    SamboStrategy --|> ArteMarcial

    ArteMarcial ..> ResultadoAtaque
    ResultadoAtaque *-- "3..6" GolpeEjecutado

    ArteMarcialFactory ..|> IArteMarcialFactory
    ArteMarcialFactory ..> ArteMarcial : crea 10 estrategias

    AtaqueManualCommand ..|> ICombateCommand
    AtaqueAleatorioCommand ..|> ICombateCommand
    ReasignarArtesCommand ..|> ICombateCommand
    InvocadorCombate o--> "*" ICombateCommand

    MotorCombate ..|> ISujetoCombate
    MotorCombate *-- "2" Jugador
    MotorCombate *-- "1" InvocadorCombate
    MotorCombate --> "1" IArteMarcialFactory
    MotorCombate o--> "*" ICombateObserver
    MotorCombate ..> EventoCombate
    EventoCombate --> TipoEventoCombate

    MainViewModel ..|> ICombateObserver
    MainViewModel --> "1" MotorCombate
    MainWindow --> "1" MainViewModel
    MainWindow ..> CatalogoWindow
```

---

## 2. Diagrama de Clases en PlantUML

```plantuml
@startuml SimuladorArtesMarciales
skinparam classAttributeIconSize 0
title Diagrama de Clases UML - Simulador de Combate de Artes Marciales

interface IGolpe <<Component>> {
    +Nombre : string
    +DanioBase : int
    +ArteMarcialOrigen : string
    +TieneEfectoEspecial : bool
    +DescripcionEfecto : string
    +CalcularEfecto() : EfectoGolpeCalculado
}

class GolpeBase <<ConcreteComponent>>
abstract class GolpeDecorator <<Decorator>>
class CuracionDecorator <<ConcreteDecorator>>
class DanioExtraDecorator <<ConcreteDecorator>>

abstract class ArteMarcial <<Strategy>> {
    +Nombre : string
    +RutaImagen : string
    +Golpes : IReadOnlyList<IGolpe>
    +SeleccionarGolpeAleatorio(rng : Random) : IGolpe
    +EjecutarAtaque(atacante : Jugador, defensor : Jugador, numeroAtaque : int, rng : Random) : ResultadoAtaque
}

class Jugador <<Context>> {
    +VidaActual : int
    +ArtesAsignadas : IReadOnlyList<ArteMarcial>
    +ArteMarcialActiva : ArteMarcial
    +CambiarArteMarcialActiva(estrategia : ArteMarcial) : void
    +AtacarConEstrategiaActiva(...) : ResultadoAtaque
    +AtacarConComboAleatorioMixto(...) : ResultadoAtaque
}

interface IArteMarcialFactory <<Factory>>
class ArteMarcialFactory <<ConcreteFactory>>
interface ICombateCommand <<Command>>
class InvocadorCombate <<Invoker>>
interface ICombateObserver <<Observer>>
interface ISujetoCombate <<Subject>>
class MotorCombate <<ConcreteSubject>>
class MainViewModel <<Observer / MVVM>>

GolpeBase ..|> IGolpe
GolpeDecorator ..|> IGolpe
GolpeDecorator o--> IGolpe
CuracionDecorator --|> GolpeDecorator
DanioExtraDecorator --|> GolpeDecorator

ArteMarcial *-- "3" IGolpe
Jugador o--> "3" ArteMarcial
Jugador --> "1" ArteMarcial : activa

KarateStrategy --|> ArteMarcial
BoxingStrategy --|> ArteMarcial
CapoeiraStrategy --|> ArteMarcial
KungFuStrategy --|> ArteMarcial
JudoStrategy --|> ArteMarcial
TaekwondoStrategy --|> ArteMarcial
WushuStrategy --|> ArteMarcial
SumoStrategy --|> ArteMarcial
AikidoStrategy --|> ArteMarcial
SamboStrategy --|> ArteMarcial

ArteMarcialFactory ..|> IArteMarcialFactory
ArteMarcialFactory ..> ArteMarcial

MotorCombate ..|> ISujetoCombate
MotorCombate *-- "2" Jugador
MotorCombate *-- "1" InvocadorCombate
MotorCombate --> IArteMarcialFactory
MotorCombate o--> "*" ICombateObserver
MainViewModel ..|> ICombateObserver
MainViewModel --> MotorCombate
@enduml
```

> El archivo completo y detallado en formato `.puml` se encuentra en [DIAGRAMA_CLASES.puml](DIAGRAMA_CLASES.puml).
