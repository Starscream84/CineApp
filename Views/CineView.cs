using CineApp.Controllers;
using CineApp.Models;
using CineApp.Utils;
using System;

namespace CineApp.Views
{
    public class CineView
    {
        private readonly CineController controller;
        private Cine cine;

        public CineView(CineController controller)
        {
            this.controller = controller;
        }

        public void CineAcceso()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" Bienvenido a Cine Broadway");
            Console.ResetColor();

            EmpleadoView empleadoView = new EmpleadoView(controller.Empleados);
            Empleado empleado = empleadoView.MostrarAcceso();

            if (empleado == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Acceso denegado.");
                Console.ResetColor();
                return;
            }

            Console.Clear();
            new MenuController(controller, empleado).IniciarMenu();
            
        }

        public int MostrarMenu()
        {
            Console.WriteLine("\n  ----------------------");
            Console.WriteLine(" *     Menu Principal   *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine(" * 1. Peliculas         *");
            Console.WriteLine(" * 2. Funciones         *");
            Console.WriteLine(" * 3. Salas             *");
            Console.WriteLine(" * 4. Adicionales       *");
            Console.WriteLine(" * 5. Ventas            *");
            Console.WriteLine(" * 0. Salir             *");
            Console.WriteLine(" *----------------------*");

            Console.WriteLine();
            Console.Write(" Opcion: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
