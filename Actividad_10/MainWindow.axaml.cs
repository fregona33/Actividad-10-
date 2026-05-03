using System.Collections.Generic;
using Actividad_10.Services;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Actividad_10;

public partial class MainWindow : Window
{
    private Dictionary<string, Producto> catalogo;
    private List<Producto> carrito = new();
    
    public MainWindow()
    {
        InitializeComponent();
        catalogo = CatalogoService.Cargar();    
    }
}
