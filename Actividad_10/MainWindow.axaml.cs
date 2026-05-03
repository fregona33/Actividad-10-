using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    
    private void AgregarProducto_Click(object sender, RoutedEventArgs e)
    {
        string codigo = TxtCodigo.Text;
        string nombre = TxtNombre.Text;

        if (!decimal.TryParse(TxtPrecio.Text, out decimal precio))
        {
            Console.WriteLine("Precio inválido");
            return;
        }
        catalogo = CatalogoService.Cargar();

        TablaProductos.ItemsSource = catalogo.Values;
        ListaProductos.ItemsSource = catalogo.Values;
        
        var producto = new Producto(codigo, nombre, precio);
        
        catalogo[codigo] = producto;
        
        CatalogoService.Guardar(catalogo);

        // Actualizar tabla
        TablaProductos.ItemsSource = null;
        TablaProductos.ItemsSource = catalogo.Values;
        
        TxtCodigo.Text = "";
        TxtNombre.Text = "";
        TxtPrecio.Text = "";
    }
    private void AgregarClick(object sender, RoutedEventArgs e)
    {
        var producto = ListaProductos.SelectedItem as Producto;    

        if (producto != null)
        {
            carrito.Add(producto);
            ActualizarPantalla();
        }
    }
    private void ActualizarPantalla()
    {
        decimal total = carrito.Sum(p => p.Precio);
        
        TextoTotal.Text = $"Total: {total:F2}€";
        
        ListaCarrito.ItemsSource = null;
        ListaCarrito.ItemsSource = carrito;
    }
    
    private void CobrarClick(object sender, RoutedEventArgs e)
    {
        if (carrito.Count == 0) return;
        
        string nombreArchivo = $"ticket_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

        try
        {
            using (StreamWriter writer = new StreamWriter(nombreArchivo))
            {
                writer.WriteLine("---------- TICKET TPV ----------");
                writer.WriteLine($"Fecha: {DateTime.Now}");
                writer.WriteLine("--------------------------------");

                foreach (var p in carrito)
                {
                    writer.WriteLine($"{p.Nombre,-20} {p.Precio,8:C}");
                }

                writer.WriteLine("--------------------------------");
                writer.WriteLine($"TOTAL: {carrito.Sum(p => p.Precio),18:C}");
                writer.WriteLine("--------------------------------");
                writer.WriteLine("   ¡Gracias por su compra!      ");
            }
            
            carrito.Clear();
            ActualizarPantalla();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al cobrar: {ex.Message}");
        } 
    } 
}

