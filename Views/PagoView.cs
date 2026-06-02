using System;
using CineApp.Models;
using CineApp.Controllers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Views
{
    public class PagoView
    {
        private PagoController controller;

        public PagoView(Pago pago)
        {
            controller = new PagoController(pago);
        }
        
        public void MostrarPago()
        {
            Console.WriteLine("\n *---------------------------*");
            Console.WriteLine("          Forma de Pago");
            Console.WriteLine(" *---------------------------*");
            Console.WriteLine("  1. Efectivo (10% DESCUENTO)");
            Console.WriteLine("  2. Tarjeta");
            Console.WriteLine(" *---------------------------*");
            Console.WriteLine();
            Console.Write("\n Seleccione una opcion: ");
            string opcion = Console.ReadLine();

            string metodo = opcion == "1" ? "Efectivo" : "Tarjeta";
            controller.SeleccionarFormaPago(metodo);

            Console.WriteLine(" Confirmar Pago");
            controller.ConfirmarPago();
        }
    }
}
