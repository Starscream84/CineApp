using CineApp.Models;
using CineApp.Views;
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

        public void VenderEntradas(Funcion funcion, int cantidad, string asiento)
        {
            if(funcion.EntradasDisponibles >= cantidad)
            {
                Entrada nueva = new Entrada(entradas.Count + 1, funcion, cantidad, asiento);
                entradas.Add(nueva);
                funcion.EntradasDisponibles -= cantidad;
                Console.WriteLine(" Entrada vendida: " + nueva.ToString());
            }
            else
            {
                Console.WriteLine(" No hay suficientes entradas disponibles.");
            }
        }

        public void EntradasMenu()
        {
            int opcion = 0;

            do
            {
                switch (opcion)
                {
                    case 1:
                        
                        break;
                    
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
