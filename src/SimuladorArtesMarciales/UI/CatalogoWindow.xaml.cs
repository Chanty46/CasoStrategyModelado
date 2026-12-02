using System.Windows;
using SimuladorArtesMarciales.ViewModels;

namespace SimuladorArtesMarciales.UI;

public partial class CatalogoWindow : Window
{
    public CatalogoWindow(IReadOnlyList<ArteMarcialCardViewModel> catalogo)
    {
        InitializeComponent();
        ListaCatalogo.ItemsSource = catalogo;
    }

    private void Cerrar_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
