using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class SalaView
    {
        private SalaController controller;

        public SalaView(SalaController controller)
        {
            this.controller = controller;
        }

        public void MostrarSalas()
        {
            Console.WriteLine(" Salas");
            Console.WriteLine(controller.VerSala());
        }

        public void MostrarDisponibilidad()
        {
            Console.Write("\n Ingrese el ID de sala: ");
            int id = int.Parse(Console.ReadLine());
            controller.VerificarDisponibilidad(id);
            Console.WriteLine(" Disponiblidad actualizada");
        }

        public int MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("\n -----------------------");
            Console.WriteLine(" *        Salas         *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine(" * 1. Ver salas         *");
            Console.WriteLine(" * 2. Disponibilidad    *");
            Console.WriteLine(" * 0. Volver            *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine();
            Console.Write(" Opcion: ");
            return int.Parse(Console.ReadLine());
        }

    }
}
