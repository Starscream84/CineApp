using CineApp.Controllers;
using CineApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Views
{
    public class AdicionalView
    {
        private AdicionalController controller;

        public AdicionalView(List<Adicional> adicional)
        {
            controller = new AdicionalController(adicional);
        }

        public void MostrarListado()
        {
            Console.WriteLine("--- Productos Adicionales ---");
            Console.WriteLine("Id     Nombre     Precio    Cantidad    Categoria");
            Console.WriteLine(controller.Listar());
        }

        public void MostrarBusqueda()
        {
            Console.WriteLine("--- Buscar Producto ---");
            Console.Write(" Ingrese el nombre a buscar: ");
            string nombre = Console.ReadLine();
            Console.WriteLine(controller.Buscar(nombre));
        }
        public int MostrarMenu()
        {
            Console.WriteLine("\n--- Adicionales ---");
            Console.WriteLine("1. Ver adicionales");
            Console.WriteLine("2. Buscar adicional");
            Console.WriteLine("0. Volver");

            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
