using CineApp.Controllers;
using CineApp.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CineApp.Views
{
    public class PeliculaView
    {
        private PeliculaController controller;

        public PeliculaView(PeliculaController controller)
        {
            this.controller = controller;
        }

        public void MostrarListado()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" PELICULAS");
            Console.WriteLine($"\n {"ID",-4} {"TITULO",-25} {"GENERO",-20} {"DURACION",-15} {"CLASIFICACION",-15} {"IDIOMA",-20} {"AÑO",-6}");
            Console.Write(" ");
            Console.WriteLine(new string('-', 110));
            Console.ResetColor();
            Console.WriteLine(controller.Listar());
        }
       
        public void MostrarBusqueda()
        {
            Console.Clear();
            Console.WriteLine(" Buscar Pelicula");
            Console.Write(" Ingrese el nombre de la pelicula: ");
            string nombre = Console.ReadLine();
            Console.WriteLine(controller.Buscar(nombre));
        }

        public int MostrarMenu()
        {
            Console.WriteLine("\n -----------------------");
            Console.WriteLine(" *       Peliculas      *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine(" * 1. Ver peliculas     *");
            Console.WriteLine(" * 2. Buscar pelicula   *");
            Console.WriteLine(" * 0. Volver            *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine();
            Console.Write(" Opcion: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
