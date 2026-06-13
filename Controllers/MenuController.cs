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
                        PeliculaController peliculaController = new PeliculaController(new JsonRepository<Pelicula>("peliculas"));
                        peliculaController.PeliculasMenu();
                        break;
                    case 2:
                        FuncionController funcionController = new FuncionController(new JsonRepository<Funcion>("funciones"));
                        funcionController.FuncionesMenu();
                        break;
                    case 3:
                        SalaController salaController = new SalaController(new JsonRepository<Sala>("salas"));
                        salaController.SalasMenu();
                        break;
                    case 4:
                        AdicionalController adicionalController = new AdicionalController(new JsonRepository<Adicional>("adicionales"));
                        adicionalController.AdicionalesMenu();
                        break;
                    case 5:
                        VentaController ventaController = new VentaController(new JsonRepository<Venta>("ventas"));
                        ventaController.VentasMenu(empleado, new JsonRepository<Funcion> ("funciones"), new JsonRepository<Adicional>("adicionales"));
                        break;
                    case 6:
                        EntradaController entradaController = new EntradaController(cine.Entradas);
                        entradaController.EntradasMenu(new JsonRepository<Funcion>("funciones"));
                        break;
                    default:
                        break;
                }
            } while (opcion != 0);
        }
    }
}
