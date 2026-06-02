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
                        PeliculaController peliculaController = new PeliculaController(cine.Peliculas);
                        peliculaController.PeliculasMenu();
                        break;
                    case 2:
                        FuncionController funcionController = new FuncionController(cine.Funciones);
                        funcionController.FuncionesMenu();
                        break;
                    case 3:
                        SalaController salaController = new SalaController(cine.Salas);
                        salaController.SalasMenu();
                        break;
                    case 4:
                        AdicionalController adicionalController = new AdicionalController(cine.Adicionales);
                        adicionalController.AdicionalesMenu();
                        break;
                    case 5:
                        VentaController ventaController = new VentaController(cine.Ventas);
                        ventaController.VentasMenu(empleado, cine.Funciones, cine.Adicionales);
                        break;
                    case 6:
                        EntradaController entradaController = new EntradaController(cine.Entradas);
                        entradaController.EntradasMenu(cine.Funciones);
                        break;
                    default:
                        break;
                }
            } while (opcion != 0);
        }
    }
}
