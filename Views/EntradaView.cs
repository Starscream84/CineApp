using System;
using CineApp.Models;
using CineApp.Controllers;
using CineApp.Views;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Views
{
    public class EntradaView
    {
        private EntradaController controller;
        private List<Funcion> funciones;

        public EntradaView(List<Entrada> entradas, List<Funcion> funciones)
        {
            controller = new EntradaController(entradas);
            this.funciones = funciones;
        }

        public int EntradaMenu()
        {
            Console.WriteLine("\n --- Entradas ---");
            Console.WriteLine("1. Vender entrada");
            Console.WriteLine("0. Volver");
            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }

        public void MostrarVenta()
        {
            Console.WriteLine("--- Funciones disponibles ---");
            FuncionController funcionController = new FuncionController(funciones);
            Console.WriteLine(funcionController.Listar());

            Console.Write("Ingrese el ID de funcion: ");
            int idFuncion = int.Parse(Console.ReadLine());

            Funcion funcion = null;
            foreach(Funcion f in funciones)
            {
                if(f.Id == idFuncion)
                {
                    funcion = f;
                }
            }

            if(funcion == null)
            {
                Console.WriteLine("Funcion no encontrada.");
                return;
            }

            Console.Write("Ingrese cantidad de entradas: ");
            int cantidad = int.Parse(Console.ReadLine());

            controller.VenderEntradas(funcion, cantidad);
        }
    }
}
