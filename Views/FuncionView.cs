using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class FuncionView
    {
        private FuncionController controller;

        public FuncionView(List<Funcion> funciones)
        {
            controller = new FuncionController(funciones);
        }

        public void MostrarListado()
        {
            Console.WriteLine("--- Funciones ---");
            Console.WriteLine(controller.Listar());
        }

        public void MostrarBusqueda()
        {
            Console.WriteLine("--- Buscar Funcion ---");
            Console.Write(" Ingrese el nombre de la pelicula: ");
            string nombre = Console.ReadLine();
            Console.WriteLine(controller.Buscar(nombre));
        }

        public void MostrarDisponibilidad()
        {
            Console.Write("Ingrese el ID de funcion: ");
            int id = int.Parse(Console.ReadLine());

            if(controller.VerificarDisponibilidad(id))
            {
                Console.WriteLine("Hay entradas disponibles");
            }
            else
            {
                Console.WriteLine("No hay entradas disponibles");
            }
        }

        public int MostrarMenu()
        {
            Console.WriteLine("\n--- Ventas ---");
            Console.WriteLine("1. Ver funciones");
            Console.WriteLine("2. Buscar funcion");
            Console.WriteLine("3. Ver disponibilidad");
            Console.WriteLine("0. Volver");
            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }

    }
}
