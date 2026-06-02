using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class FuncionView
    {
        private FuncionController controller;

        public FuncionView(FuncionController controller)
        {
            this.controller = controller;
        }

        public void MostrarListado()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" FUNCIONES");
            Console.WriteLine($"\n {"ID",-4} {"TITULO",-20} {"SALA",-10} {"DIA Y HORARIO",-15} {"PRECIO",-10} {"DISPONIBLES", -10}");
            Console.Write(" ");
            Console.WriteLine(new string('-', 110));
            Console.ResetColor();
            Console.WriteLine(controller.Listar());
        }

        public void MostrarBusqueda()
        {
            Console.Clear();
            Console.WriteLine(" Buscar Funcion");
            Console.Write(" Ingrese el nombre de la pelicula: ");
            string nombre = Console.ReadLine();
            Console.WriteLine(controller.Buscar(nombre));
        }

        public void MostrarDisponibilidad()
        {
            Console.Clear();
            Console.Write("\n Ingrese el ID de funcion: ");
            int id = int.Parse(Console.ReadLine());

            if(controller.VerificarDisponibilidad(id))
            {
                Console.WriteLine(" Hay entradas disponibles");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" No hay entradas disponibles");
                Console.ResetColor();
            }
        }

        public int MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("\n  ----------------------");
            Console.WriteLine(" *      Funciones       *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine(" * 1. Ver funciones     *");
            Console.WriteLine(" * 2. Buscar funcion    *");
            Console.WriteLine(" * 3. Disponibilidad    *");
            Console.WriteLine(" * 0. Volver");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine();
            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
