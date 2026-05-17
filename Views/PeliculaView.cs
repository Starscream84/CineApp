using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public static class PeliculaView
    {
        public static void MostrarLista(List<Pelicula> peliculas)
        {
            Console.WriteLine("\n--- Películas ---");
            if (!peliculas.Any()) { Console.WriteLine("No hay películas cargadas."); return; }
            foreach (var p in peliculas) Console.WriteLine(p);
        }

        public static void MenuPeliculas(PeliculaController ctrl)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- PELÍCULAS ---");
                Console.WriteLine("1. Agregar  2. Listar  3. Buscar  0. Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Nombre: "); var nombre = Console.ReadLine() ?? "";
                        Console.Write("Género: "); var genero = Console.ReadLine() ?? "";
                        Console.Write("Duración (min): "); int.TryParse(Console.ReadLine(), out int dur);
                        Console.Write("Clasificación (ATP/+13/+16/+18): "); var clas = Console.ReadLine() ?? "";
                        Console.Write("Idioma: "); var idioma = Console.ReadLine() ?? "";
                        Console.Write("Año: "); int.TryParse(Console.ReadLine(), out int anio);
                        break;
                    case "2":
                        MostrarLista(ctrl.Listar());
                        break;
                    case "3":
                        Console.Write("Nombre a buscar: "); var busq = Console.ReadLine() ?? "";
                        var p = ctrl.Buscar(busq);
                        Console.WriteLine(p == null ? "No encontrada." : $"Encontrada: {p}");
                        break;
                    case "0": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }
    }
}
