using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.Json;
namespace Actividad_10.Services;

public static class CatalogoService
{
    public static Dictionary<string, Producto> Cargar()
    {
        try
        {
            string json = File.ReadAllText("catalogo.json");
            return JsonSerializer.Deserialize<Dictionary<string, Producto>>(json);
        }
        catch(FileNotFoundException)
        {
            return new Dictionary<string, Producto>();  
        }
    }

    public static void Guardar(Dictionary<string, Producto> catalogo)
    {
        string json = JsonSerializer.Serialize(catalogo);
        File.WriteAllText("catalogo.json", json);
    }
}