using CineApp.Controllers;
using CineApp.Models;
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
            Console.WriteLine($"--- Bienvenido a {cine.Nombre} ---");

            EmpleadoView empleadoView = new EmpleadoView(cine.Empleados);
            Empleado empleado = empleadoView.MostrarAcceso();

            if (empleado == null)
            {
                Console.WriteLine(" Acceso denegado.");
                return;
            }
            
            Console.WriteLine($"Bienvenido, {empleado.Nombre}");
            new MenuController(cine, empleado).IniciarMenu();
            
        }

        public int MostrarMenu()
        {
            Console.WriteLine("- Menu Principal -");
            Console.WriteLine("1. Peliculas");
            Console.WriteLine("2. Funciones");
            Console.WriteLine("3. Salas");
            Console.WriteLine("4. Adicionales");
            Console.WriteLine("5. Ventas");
            Console.WriteLine("0. Salir");

            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
