using CineApp.Controllers;
using CineApp.Models;
using CineApp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CineApp.Views
{
    public class CineView
    {
        private CineController controller;
        private Cine cine;

        public CineView()
        {
            cine = new Cine("Cine Broadway");
            controller = new CineController(cine);
        }

        public CineView(Cine cine)
        {
            this.cine = cine;
            controller = new CineController(cine);
        } 

        public void CineAcceso()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" Bienvenido a {cine.Nombre}");
            Console.ResetColor();

            EmpleadoView empleadoView = new EmpleadoView(new JsonRepository<Empleado>("empleados"));
            Empleado empleado = empleadoView.MostrarAcceso();

            if (empleado == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Acceso denegado.");
                Console.ResetColor();
                return;
            }

            Console.Clear();
            new MenuController(cine, empleado).IniciarMenu();
            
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
