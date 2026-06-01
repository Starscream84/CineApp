using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class PeliculaView
    {
        private PeliculaController controller;

        public PeliculaView(List<Pelicula> peliculas)
        {
            controller = new PeliculaController(peliculas);
        }

        public void MostrarListado()
        {
            Console.WriteLine("--- Peliculas ---");
            Console.WriteLine(controller.Listar());
        }
       
        public void MostrarBusqueda()
        {
            Console.WriteLine("--- Buscar Pelicula ---");
            Console.Write(" Ingrese el nombre de la pelicula: ");
            string nombre = Console.ReadLine();
            Console.WriteLine(controller.Buscar(nombre));
        }

        public int MostrarMenu()
        {
            Console.WriteLine("\n--- Peliculas ---");
            Console.WriteLine("1. Ver peliculas");
            Console.WriteLine("2. Buscar pelicula");
            Console.WriteLine("0. Volver");

            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
