using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class SalaView
    {
        private SalaController controller;

        public SalaView(List<Sala> salas)
        {
            controller = new SalaController(salas);
        }

        public void MostrarSalas()
        {
            Console.WriteLine("--- Salas ---");
            Console.WriteLine(controller.VerSala());
        }

        public void MostrarDisponibilidad()
        {
            Console.Write("Ingrese el ID de sala: ");
            int id = int.Parse(Console.ReadLine());
            controller.VerificarDisponibilidad(id);
            Console.WriteLine("Disponiblidad actualizada");
        }

        public int MostrarMenu()
        {
            Console.WriteLine("\n--- Salas ---");
            Console.WriteLine("1. Ver salas");
            Console.WriteLine("2. Ver disponibilidad");
            Console.WriteLine("0. Volver");

            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }

    }
}
