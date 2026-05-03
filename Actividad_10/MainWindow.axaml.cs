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
    // 1. Event Handler para añadir productos al carrito
    private void AgregarClick(object sender, RoutedEventArgs e)
    {
        CatalogoService.Guardar(catalogo);
        // Simulamos la selección de un producto del catálogo
        ListaProductos.ItemsSource = catalogo.Values;
        var producto = ListaProductos.SelectedItem as Producto;    

        if (producto != null)
        {
            carrito.Add(producto);
            ActualizarPantalla();
        }
    }
    
    private void ActualizarPantalla()
    {
        // Usamos el método .Sum() de LINQ para calcular el total al instante[cite: 1]
        decimal total = carrito.Sum(p => p.Precio);

        // Actualizamos los controles con los nombres definidos en la Fase 3[cite: 1]
        TextoTotal.Text = $"Total: {total:F2}€";

        // Refrescamos el ListBox del carrito[cite: 1]
        ListaCarrito.ItemsSource = null;
        ListaCarrito.ItemsSource = carrito;
    }

    // 3. Generación del Ticket: StreamWriter y sentencia using[cite: 1]
    private void CobrarClick(object sender, RoutedEventArgs e)
    {
        if (carrito.Count == 0) return;

        // Nombre de archivo con fecha para evitar duplicados[cite: 1]
        string nombreArchivo = $"ticket_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

        try
        {
            // El 'using' garantiza que el archivo se cierre y libere correctamente[cite: 1]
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
                // Usamos LINQ de nuevo para el total final del ticket[cite: 1]
                writer.WriteLine($"TOTAL: {carrito.Sum(p => p.Precio),18:C}");
                writer.WriteLine("--------------------------------");
                writer.WriteLine("   ¡Gracias por su compra!      ");
            }

            // Limpiamos el carrito tras generar el ticket[cite: 1]
            carrito.Clear();
            ActualizarPantalla();
        }
        catch (Exception ex)
        {
            // Manejo de errores básico para evitar que la app se cierre[cite: 1]
            Console.WriteLine($"Error al cobrar: {ex.Message}");
        } 
    } 
}

