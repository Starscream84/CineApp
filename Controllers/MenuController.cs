using CineApp.Models;
using CineApp.Utils;
using CineApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class MenuController
    {
        private readonly CineController cineController;
        private readonly Empleado empleado;

        public MenuController(CineController cineController, Empleado empleado) 
        {
            this.cineController = cineController;
            this.empleado = empleado;
        }
        public void IniciarMenu()
        {
            int opcion = 0;
            CineView view = new CineView(cineController);

            do
            {
                opcion = view.MostrarMenu();
                switch (opcion)
                {
                    case 1:
                        cineController.Peliculas.PeliculasMenu();
                        break;
                    case 2:
                        cineController.Funciones.FuncionesMenu();
                        break;
                    case 3:
                        cineController.Salas.SalasMenu();
                        break;
                    case 4:
                        cineController.Adicionales.AdicionalesMenu();
                        break;
                    case 5:
                        cineController.Ventas.VentasMenu(empleado);
                        break;
                    case 0:
                        Console.WriteLine(" Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
