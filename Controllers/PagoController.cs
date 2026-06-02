using System;
using CineApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class PagoController
    {
        private Pago pago;

        public PagoController(Pago pago)
        {
            this.pago = pago;
        }

        public void SeleccionarFormaPago(string metodo)
        {
            pago.MetodoPago = metodo;
            Console.WriteLine("Forma de pago seleccionada: " + metodo);

            if(metodo == "Efectivo")
            {
                Console.WriteLine(" ¡10% de DESCUENTO por pagar en efectivo!");
                Console.WriteLine($" Original: ${pago.Venta.Total:F2}");
                Console.WriteLine($" Descuento: ${pago.Venta.Total * 0.10:F2}");
                Console.WriteLine($" Total a pagar: ${pago.Venta.Total * 0.90:F2}");
            }
        }

        public bool ConfirmarPago()
        {
            bool resultado = pago.ProcesarPago();
            if(resultado)
            {
                Console.WriteLine(" Pago confirmado. Total: " + pago.ObtenerMonto());
            }
            else
            {
                Console.WriteLine("Pago rechazado");
            }
            return resultado;
        }
    }
}
