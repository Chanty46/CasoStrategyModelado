using System.Windows;
using SimuladorArtesMarciales.UI;
using SimuladorArtesMarciales.ViewModels;

namespace SimuladorArtesMarciales;

/// <summary>
/// Ventana principal de la aplicación WPF enlazada al <see cref="MainViewModel"/>.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
    }

    private void VerCatalogo_Click(object sender, RoutedEventArgs e)
    {
        var ventana = new CatalogoWindow(_viewModel.ObtenerCatalogoCompleto())
        {
            Owner = this
        };
        ventana.ShowDialog();
    }
}
