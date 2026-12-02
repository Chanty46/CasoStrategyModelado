using SimuladorArtesMarciales.Engine;
using SimuladorArtesMarciales.Factories;
using SimuladorArtesMarciales.Models;
using SimuladorArtesMarciales.Observers;
using SimuladorArtesMarciales.Strategies.Artes;
using SimuladorArtesMarciales.ViewModels;

namespace SimuladorArtesMarciales.Tests;

public class SimuladorCombateTests
{
    [Fact]
    public void Factory_DebeCrearExactamente10ArtesMarcialesCon3GolpesYReglasValidas()
    {
        var factory = new ArteMarcialFactory();
        var catalogo = factory.CrearCatalogoCompleto();

        Assert.Equal(10, catalogo.Count);
        Assert.Equal(10, catalogo.Select(a => a.Nombre).Distinct(StringComparer.OrdinalIgnoreCase).Count());

        foreach (var arte in catalogo)
        {
            Assert.Equal(3, arte.Golpes.Count);
            Assert.Contains(arte.Golpes, g => g.TieneEfectoEspecial);

            foreach (var golpe in arte.Golpes)
            {
                Assert.InRange(golpe.DanioBase, 5, 50);
            }
        }
    }

    [Fact]
    public void Factory_AsignarTresAleatorias_NoDebeTenerDuplicados()
    {
        var factory = new ArteMarcialFactory();
        var rng = new Random(42);

        for (int i = 0; i < 30; i++)
        {
            var tres = factory.AsignarTresAleatorias(rng);
            Assert.Equal(3, tres.Count);
            Assert.Equal(3, tres.Select(a => a.Nombre).Distinct().Count());
        }
    }

    [Fact]
    public void Decorator_PeiTsu_DebeAplicarCuracionYDanioExtraCombinados()
    {
        var kungFu = new KungFuStrategy();
        var peiTsu = kungFu.Golpes.Single(g => g.Nombre == "Pei Tsu");
        var efecto = peiTsu.CalcularEfecto();

        Assert.Equal(22, efecto.DanioBase);
        Assert.Equal(5, efecto.DanioExtra);
        Assert.Equal(10, efecto.Curacion);
        Assert.Equal(27, efecto.DanioTotal);
        Assert.Contains("aumenta la vida en 10", peiTsu.DescripcionEfecto);
        Assert.Contains("reduce en 5 más al enemigo", peiTsu.DescripcionEfecto);
    }

    [Fact]
    public void Jugador_CuracionNoDebeExcederVidaMaxima200()
    {
        var factory = new ArteMarcialFactory();
        var jugador = new Jugador("Player 1", true, factory.AsignarTresAleatorias(new Random(1)));

        jugador.RecibirDanio(4);
        int curado = jugador.Curar(10);

        Assert.Equal(4, curado);
        Assert.Equal(200, jugador.VidaActual);
    }

    [Fact]
    public void Player1_AtaqueManual_DebeGenerarEntre3Y6GolpesSoloDeArteActiva()
    {
        var factory = new ArteMarcialFactory();
        var artes = new[]
        {
            factory.CrearPorNombre("Karate"),
            factory.CrearPorNombre("Boxing"),
            factory.CrearPorNombre("Capoeira")
        };

        var p1 = new Jugador("Player 1", true, artes);
        var p2 = new Jugador("Player 2", false, factory.AsignarTresAleatorias(new Random(2)));

        p1.SeleccionarArtePorIndice(1); // Boxing
        Assert.Equal("Boxing", p1.ArteMarcialActiva.Nombre);

        var rng = new Random(123);
        for (int i = 1; i <= 15; i++)
        {
            p2.ReiniciarVida();
            var resultado = p1.AtacarConEstrategiaActiva(p2, i, rng);

            Assert.InRange(resultado.Golpes.Count, 3, 6);
            Assert.All(resultado.Golpes, g => Assert.Equal("Boxing", g.ArteMarcial));
            Assert.Single(resultado.ArtesMarcialesUsadas);
            Assert.Equal("Boxing", resultado.ArtesMarcialesUsadas[0]);
        }
    }

    [Fact]
    public void Player2_AtaqueAleatorio_DebeGenerarEntre3Y6GolpesDeSus3Artes()
    {
        var factory = new ArteMarcialFactory();
        var artesP2 = factory.AsignarTresAleatorias(new Random(99));
        var nombresPermitidos = artesP2.Select(a => a.Nombre).ToHashSet();

        var p1 = new Jugador("Player 1", true, factory.AsignarTresAleatorias(new Random(11)));
        var p2 = new Jugador("Player 2", false, artesP2);

        var rng = new Random(77);
        bool huboComboMixto = false;

        for (int i = 1; i <= 20; i++)
        {
            p1.ReiniciarVida();
            var resultado = p2.AtacarConComboAleatorioMixto(p1, i, rng);

            Assert.InRange(resultado.Golpes.Count, 3, 6);
            Assert.All(resultado.Golpes, g => Assert.Contains(g.ArteMarcial, nombresPermitidos));

            if (resultado.ArtesMarcialesUsadas.Count > 1)
                huboComboMixto = true;
        }

        Assert.True(huboComboMixto);
    }

    [Fact]
    public void MotorCombate_DebeBloquearAtaquesAlLlegarACeroOYPermitirReiniciar()
    {
        var motor = new MotorCombate(new ArteMarcialFactory(), new Random(10));
        int safety = 0;

        while (!motor.CombateTerminado && safety++ < 50)
        {
            motor.AtacarJugador1();
        }

        Assert.True(motor.CombateTerminado);
        Assert.NotNull(motor.Ganador);
        Assert.Equal("Player 1", motor.Ganador!.Nombre);
        Assert.True(motor.Jugador2.VidaActual <= 0);

        int ataquesPrevios = motor.BitacoraJugador1.Count;
        var bloqueado = motor.AtacarJugador1();
        Assert.Null(bloqueado);
        Assert.Equal(ataquesPrevios, motor.BitacoraJugador1.Count);

        motor.ReiniciarCombate();
        Assert.False(motor.CombateTerminado);
        Assert.Null(motor.Ganador);
        Assert.Equal(200, motor.Jugador1.VidaActual);
        Assert.Equal(200, motor.Jugador2.VidaActual);
        Assert.Empty(motor.BitacoraJugador1);
        Assert.Empty(motor.BitacoraJugador2);
    }

    [Fact]
    public void MotorCombate_DebeNotificarObservadoresYActualizarViewModel()
    {
        var motor = new MotorCombate(new ArteMarcialFactory(), new Random(5));
        var vm = new MainViewModel(motor, new ArteMarcialFactory());
        var espia = new ObservadorEspia();
        motor.Suscribir(espia);

        motor.SeleccionarArteJugador1(2);
        motor.ReasignarArtesJugador2();
        motor.AtacarJugador1();
        motor.AtacarJugador2();

        Assert.Contains(TipoEventoCombate.EstrategiaCambiada, espia.Eventos);
        Assert.Contains(TipoEventoCombate.ArtesReasignadas, espia.Eventos);
        Assert.Contains(TipoEventoCombate.AtaqueEjecutado, espia.Eventos);

        Assert.Single(vm.BitacoraGolpesJ1);
        Assert.Single(vm.BitacoraGolpesJ2);
        Assert.Equal(3, vm.ArtesJ1.Count);
        Assert.Equal(3, vm.ArtesJ2.Count);
    }

    private sealed class ObservadorEspia : ICombateObserver
    {
        public List<TipoEventoCombate> Eventos { get; } = new();

        public void AlActualizarCombate(EventoCombate evento)
        {
            Eventos.Add(evento.Tipo);
        }
    }
}
