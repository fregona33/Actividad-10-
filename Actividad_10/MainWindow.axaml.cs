using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Actividad_10;

public partial class MainWindow : Window
{
    private List<Producto> carrito = new();

    private void AgregarProducto(object sender, RoutedEventArgs e)
    {
        carrito.Add(producto);
        ActualizarTotal();
    }
    public MainWindow()
    {
        InitializeComponent();
    }
}