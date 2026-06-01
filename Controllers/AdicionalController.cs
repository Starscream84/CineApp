using CineApp.Interfaces;
using CineApp.Models;
using CineApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class AdicionalController : IReportable
    {
        private List<Adicional> adicional;

        public AdicionalController(List<Adicional> adicional)
        {
            this.adicional = adicional;
        }

        public string Listar()
        {
            string resultado = "";
            foreach (Adicional a in adicional)
            {
                resultado += a.ToString() + "\n";
            }
            return resultado;
        }

        public string Buscar(string nombre)
        {
            foreach (Adicional a in adicional)
            {
                if (a.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return a.ToString();
                }
            }
            return " Producto no encontrado";
        }

        public void AdicionalesMenu()
        {
            int opcion = 0;

            do
            {
                opcion = new AdicionalView(adicional).MostrarMenu();
                switch (opcion)
                {
                    case 1:
                        new AdicionalView(adicional).MostrarListado();
                        break;
                    case 2:
                        new AdicionalView(adicional).MostrarBusqueda();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
