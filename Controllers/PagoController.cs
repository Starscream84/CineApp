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
