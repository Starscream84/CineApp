using CineApp.Models;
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
        private Cine cine;
        private Empleado empleado;

        public MenuController(Cine cine, Empleado empleado) 
        {
            this.cine = cine;
            this.empleado = empleado;
        }
        public void IniciarMenu()
        {
            int opcion = 0;
            CineView view = new CineView(cine);

            do
            {
                opcion = view.MostrarMenu();
                switch (opcion)
                {
                    case 1:
                        new PeliculaController(cine.Peliculas).PeliculasMenu();
                        break;
                    case 2:
                        new FuncionController(cine.Funciones).FuncionesMenu();
                        break;
                    case 3:
                        new SalaController(cine.Salas).SalasMenu();
                        break;
                    case 4:
                        new AdicionalController(cine.Adicionales).AdicionalesMenu();
                        break;
                    case 5:
                        new VentaController(cine.Ventas).VentasMenu(empleado, cine.Funciones, cine.Adicionales);
                        break;
                    case 6:
                        new EntradaController(cine.Entradas).EntradasMenu(cine.Funciones);
                        break;
                    default:
                        break;
                }
            } while (opcion != 0);
        }
    }
}
