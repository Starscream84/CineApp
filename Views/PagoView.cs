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
            Console.WriteLine("--- Forma de Pago ---");
            Console.WriteLine("1. Efectivo");
            Console.WriteLine("2. Tarjeta");
            Console.Write("Seleccione una opcion: ");
            string opcion = Console.ReadLine();

            string metodo = opcion == "1" ? "Efectivo" : "Tarjeta";
            controller.SeleccionarFormaPago(metodo);

            Console.WriteLine("--- Confirmar Pago ---");
            controller.ConfirmarPago();
        }
    }
}
