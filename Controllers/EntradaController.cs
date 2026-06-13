using CineApp.Models;
using CineApp.Views;
using CineApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class EntradaController
    {
        private List<Entrada> entradas;
      
        public EntradaController(List<Entrada> entradas)
        {
            this.entradas = entradas;
        }

        public void VenderEntradas(Funcion funcion, int cantidad)
        {
            if(funcion.EntradasDisponibles >= cantidad)
            {
                Entrada nueva = new Entrada(entradas.Count + 1, funcion, cantidad);
                entradas.Add(nueva);
                funcion.EntradasDisponibles -= cantidad;
                Console.WriteLine(" Entrada vendida: " + nueva.ToString());
            }
            else
            {
                Console.WriteLine(" No hay suficientes entradas disponibles.");
            }
        }

        public void EntradasMenu(IRepository<Funcion> funciones)
        {
            int opcion = 0;
            EntradaView view = new EntradaView(this, funciones);

            do
            {
                opcion = view.EntradaMenu();
                switch (opcion)
                {
                    case 1:
                        view.MostrarVenta();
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
