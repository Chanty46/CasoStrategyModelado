using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SimuladorArtesMarciales.Engine;
using SimuladorArtesMarciales.Factories;
using SimuladorArtesMarciales.Models;
using SimuladorArtesMarciales.Observers;

namespace SimuladorArtesMarciales.ViewModels;

/// <summary>
/// ViewModel principal (patrón MVVM + Observer) que observa a <see cref="MotorCombate"/>
/// y actualiza automáticamente barras de vida, tarjetas, imágenes de ataque y bitácoras en memoria.
/// </summary>
public sealed class MainViewModel : INotifyPropertyChanged, ICombateObserver
{
    private readonly MotorCombate _motor;
    private readonly IArteMarcialFactory _factory;

    private int _vidaJ1;
    private int _vidaJ2;
    private string _ultimoResumenJ1 = "Selecciona un arte marcial y presiona Atacar.";
    private string _ultimoResumenJ2 = "Ataca con un combo aleatorio de 3 a 6 golpes mixtos.";
    private bool _combateTerminado;
    private string _mensajeGanador = string.Empty;

    public MainViewModel() : this(new MotorCombate(), new ArteMarcialFactory())
    {
    }

    public MainViewModel(MotorCombate motor, IArteMarcialFactory factory)
    {
        _motor = motor ?? throw new ArgumentNullException(nameof(motor));
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));

        _motor.Suscribir(this);

        AtacarJ1Command = new RelayCommand(_ => _motor.AtacarJugador1(), _ => !CombateTerminado);
        AtacarJ2Command = new RelayCommand(_ => _motor.AtacarJugador2(), _ => !CombateTerminado);
        AtacarseCommand = new RelayCommand(_ => _motor.Atacarse(), _ => !CombateTerminado);
        ReasignarJ1Command = new RelayCommand(_ => _motor.ReasignarArtesJugador1(), _ => !CombateTerminado);
        ReasignarJ2Command = new RelayCommand(_ => _motor.ReasignarArtesJugador2(), _ => !CombateTerminado);
        ReiniciarCommand = new RelayCommand(_ => _motor.ReiniciarCombate());
        SeleccionarArteJ1Command = new RelayCommand(
            param =>
            {
                if (param is int idx)
                    _motor.SeleccionarArteJugador1(idx);
                else if (param is string s && int.TryParse(s, out int parsed))
                    _motor.SeleccionarArteJugador1(parsed);
            },
            _ => !CombateTerminado);

        SincronizarEstadoCompleto();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<ArteMarcialCardViewModel> ArtesJ1 { get; } = new();
    public ObservableCollection<ArteMarcialCardViewModel> ArtesJ2 { get; } = new();
    public ObservableCollection<ImagenAtaqueViewModel> ImagenesAtaqueJ1 { get; } = new();
    public ObservableCollection<ImagenAtaqueViewModel> ImagenesAtaqueJ2 { get; } = new();
    public ObservableCollection<string> BitacoraGolpesJ1 { get; } = new();
    public ObservableCollection<string> BitacoraGolpesJ2 { get; } = new();
    public ObservableCollection<string> BitacoraEfectosJ1 { get; } = new();
    public ObservableCollection<string> BitacoraEfectosJ2 { get; } = new();

    public RelayCommand AtacarJ1Command { get; }
    public RelayCommand AtacarJ2Command { get; }
    public RelayCommand AtacarseCommand { get; }
    public RelayCommand ReasignarJ1Command { get; }
    public RelayCommand ReasignarJ2Command { get; }
    public RelayCommand ReiniciarCommand { get; }
    public RelayCommand SeleccionarArteJ1Command { get; }

    public int VidaJ1
    {
        get => _vidaJ1;
        private set
        {
            if (_vidaJ1 != value)
            {
                _vidaJ1 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(VidaJ1Barra));
                OnPropertyChanged(nameof(TextoVidaJ1));
                OnPropertyChanged(nameof(ColorBarraJ1));
            }
        }
    }

    public int VidaJ2
    {
        get => _vidaJ2;
        private set
        {
            if (_vidaJ2 != value)
            {
                _vidaJ2 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(VidaJ2Barra));
                OnPropertyChanged(nameof(TextoVidaJ2));
                OnPropertyChanged(nameof(ColorBarraJ2));
            }
        }
    }

    public int VidaJ1Barra => Math.Clamp(VidaJ1, 0, Jugador.VidaMaxima);
    public int VidaJ2Barra => Math.Clamp(VidaJ2, 0, Jugador.VidaMaxima);
    public string TextoVidaJ1 => $"{Math.Max(0, VidaJ1)} de {Jugador.VidaMaxima}";
    public string TextoVidaJ2 => $"{Math.Max(0, VidaJ2)} de {Jugador.VidaMaxima}";
    public string ColorBarraJ1 => ObtenerColorVida(VidaJ1);
    public string ColorBarraJ2 => ObtenerColorVida(VidaJ2);

    public string UltimoResumenJ1
    {
        get => _ultimoResumenJ1;
        private set { _ultimoResumenJ1 = value; OnPropertyChanged(); }
    }

    public string UltimoResumenJ2
    {
        get => _ultimoResumenJ2;
        private set { _ultimoResumenJ2 = value; OnPropertyChanged(); }
    }

    public bool CombateTerminado
    {
        get => _combateTerminado;
        private set
        {
            if (_combateTerminado != value)
            {
                _combateTerminado = value;
                OnPropertyChanged();
                AtacarJ1Command.RaiseCanExecuteChanged();
                AtacarJ2Command.RaiseCanExecuteChanged();
                AtacarseCommand.RaiseCanExecuteChanged();
                ReasignarJ1Command.RaiseCanExecuteChanged();
                ReasignarJ2Command.RaiseCanExecuteChanged();
                SeleccionarArteJ1Command.RaiseCanExecuteChanged();
            }
        }
    }

    public string MensajeGanador
    {
        get => _mensajeGanador;
        private set { _mensajeGanador = value; OnPropertyChanged(); }
    }

    public IReadOnlyList<ArteMarcialCardViewModel> ObtenerCatalogoCompleto()
    {
        return _factory.CrearCatalogoCompleto()
            .Select((a, idx) => new ArteMarcialCardViewModel(a, idx, false))
            .ToList();
    }

    public void AlActualizarCombate(EventoCombate evento)
    {
        SincronizarEstadoCompleto(evento);
    }

    private void SincronizarEstadoCompleto(EventoCombate? evento = null)
    {
        VidaJ1 = _motor.Jugador1.VidaActual;
        VidaJ2 = _motor.Jugador2.VidaActual;
        CombateTerminado = _motor.CombateTerminado;
        MensajeGanador = _motor.Ganador is not null
            ? $"¡{_motor.Ganador.Nombre} GANA EL COMBATE!"
            : string.Empty;

        ActualizarTarjetas(_motor.Jugador1, ArtesJ1, marcarActiva: true);
        ActualizarTarjetas(_motor.Jugador2, ArtesJ2, marcarActiva: false);

        if (evento is null || evento.Tipo == TipoEventoCombate.JuegoReiniciado)
        {
            ImagenesAtaqueJ1.Clear();
            ImagenesAtaqueJ1.Add(new ImagenAtaqueViewModel(
                _motor.Jugador1.ArteMarcialActiva.Nombre,
                ArteMarcialCardViewModel.ConvertirAPackUri(_motor.Jugador1.ArteMarcialActiva.RutaImagen)));

            ImagenesAtaqueJ2.Clear();
            foreach (var arte in _motor.Jugador2.ArtesAsignadas)
            {
                ImagenesAtaqueJ2.Add(new ImagenAtaqueViewModel(
                    arte.Nombre,
                    ArteMarcialCardViewModel.ConvertirAPackUri(arte.RutaImagen)));
            }

            BitacoraGolpesJ1.Clear();
            BitacoraGolpesJ2.Clear();
            BitacoraEfectosJ1.Clear();
            BitacoraEfectosJ2.Clear();
            UltimoResumenJ1 = $"Estrategia lista: {_motor.Jugador1.ArteMarcialActiva.Nombre}. Presiona Atacar.";
            UltimoResumenJ2 = "Combo aleatorio mixto (3 a 6 golpes entre sus 3 artes).";
            return;
        }

        if (evento.Tipo == TipoEventoCombate.EstrategiaCambiada ||
            (evento.Tipo == TipoEventoCombate.ArtesReasignadas && evento.JugadorAfectado == _motor.Jugador1.Nombre))
        {
            ImagenesAtaqueJ1.Clear();
            ImagenesAtaqueJ1.Add(new ImagenAtaqueViewModel(
                _motor.Jugador1.ArteMarcialActiva.Nombre,
                ArteMarcialCardViewModel.ConvertirAPackUri(_motor.Jugador1.ArteMarcialActiva.RutaImagen)));
            UltimoResumenJ1 = $"Estrategia activa: {_motor.Jugador1.ArteMarcialActiva.Nombre}";
        }

        if (evento.Tipo == TipoEventoCombate.ArtesReasignadas && evento.JugadorAfectado == _motor.Jugador2.Nombre)
        {
            ImagenesAtaqueJ2.Clear();
            foreach (var arte in _motor.Jugador2.ArtesAsignadas)
            {
                ImagenesAtaqueJ2.Add(new ImagenAtaqueViewModel(
                    arte.Nombre,
                    ArteMarcialCardViewModel.ConvertirAPackUri(arte.RutaImagen)));
            }
            UltimoResumenJ2 = "Nuevas artes asignadas para Player 2.";
        }

        if (evento.UltimoAtaque is not null && evento.Tipo == TipoEventoCombate.AtaqueEjecutado)
        {
            var res = evento.UltimoAtaque;
            if (res.NombreAtacante == _motor.Jugador1.Nombre)
            {
                ActualizarImagenesAtaque(res, ImagenesAtaqueJ1);
                UltimoResumenJ1 = res.ResumenCombo;
                BitacoraGolpesJ1.Add(res.ResumenCombo);
                foreach (var efecto in res.MensajesEfectosEspeciales)
                {
                    BitacoraEfectosJ1.Add($"{res.NumeroAtaque}. {efecto}");
                }
            }
            else
            {
                ActualizarImagenesAtaque(res, ImagenesAtaqueJ2);
                UltimoResumenJ2 = res.ResumenCombo;
                BitacoraGolpesJ2.Add(res.ResumenCombo);
                foreach (var efecto in res.MensajesEfectosEspeciales)
                {
                    BitacoraEfectosJ2.Add($"{res.NumeroAtaque}. {efecto}");
                }
            }
        }
    }

    private static void ActualizarTarjetas(
        Jugador jugador,
        ObservableCollection<ArteMarcialCardViewModel> destino,
        bool marcarActiva)
    {
        destino.Clear();
        for (int i = 0; i < jugador.ArtesAsignadas.Count; i++)
        {
            var arte = jugador.ArtesAsignadas[i];
            bool esActiva = marcarActiva &&
                            arte.Nombre.Equals(jugador.ArteMarcialActiva.Nombre, StringComparison.OrdinalIgnoreCase);
            destino.Add(new ArteMarcialCardViewModel(arte, i, esActiva));
        }
    }

    private static void ActualizarImagenesAtaque(
        ResultadoAtaque resultado,
        ObservableCollection<ImagenAtaqueViewModel> destino)
    {
        destino.Clear();
        for (int i = 0; i < resultado.ArtesMarcialesUsadas.Count; i++)
        {
            destino.Add(new ImagenAtaqueViewModel(
                resultado.ArtesMarcialesUsadas[i],
                ArteMarcialCardViewModel.ConvertirAPackUri(resultado.RutasImagenesUsadas[i])));
        }
    }

    private static string ObtenerColorVida(int vida)
    {
        if (vida > 100) return "#10B981";
        if (vida > 50) return "#F59E0B";
        return "#EF4444";
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
