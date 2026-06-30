using System;
using CineApp.Models;
using CineApp.Controllers;
using CineApp.Interfaces;
using CineApp.Utils;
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
        private readonly FuncionController funcionController;

        public EntradaView(EntradaController controller, IRepository<Funcion> repoFunciones)
        {
            this.controller = controller;
            this.funcionController = funcionController;
        }

        public int EntradaMenu()
        {
            Console.Clear();
            Console.WriteLine("\n  ----------------------");
            Console.WriteLine(" *       Entradas       *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine(" * 1. Vender entrada    *");
            Console.WriteLine(" * 0. Volver            *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine();
            Console.Write(" Opcion: ");
            return int.Parse(Console.ReadLine());
        }

        public void MostrarVenta()
        {
            Console.Clear();
            Console.WriteLine(" Funciones disponibles");
            Console.WriteLine(funcionController.Listar());

            Console.Write(" Ingrese el ID de funcion: ");
            int idFuncion = int.Parse(Console.ReadLine());

            Funcion funcion = funcionController.BuscarPorId(idFuncion);

            if(funcion == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Funcion no encontrada.");
                Console.ResetColor();
                return;
            }

            Console.Write(" Ingrese cantidad de entradas: ");
            int cantidad = int.Parse(Console.ReadLine());

            controller.VenderEntradas(funcion, cantidad);
        }
    }
}
