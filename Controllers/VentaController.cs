using CineApp.Models;
using CineApp.Views;
namespace CineApp.Controllers
{
    public class VentaController
    {
        private List<Venta> ventas;
        public VentaController(List<Venta> ventas)
        {
            this.ventas = ventas;
        }

        public void RegistrarVenta(Venta venta)
        {
            ventas.Add(venta);
            Console.WriteLine(" Venta registrada: " + venta.ToString());
        }

        public void CalcularTotal(Venta venta)
        {
            venta.Subtotal = 0;

            foreach(Entrada e in venta.Entradas)
            {
                venta.Subtotal += e.Total;
            }

            foreach(Adicional a in venta.Adicionales)
            {
                venta.Subtotal += a.Total;
            }

            venta.Total = venta.Subtotal;
            Console.WriteLine(" Total calculado: " + venta.Total);
        }

        public void VentasMenu(Empleado empleado, List<Funcion> funciones, List<Adicional> adicionales)
        {
            int opcion;
            VentaView view = new VentaView(ventas);

            do
            {
                opcion = view.VentaMenu();

                switch (opcion)
                {
                    case 1:
                        view.MostrarRegistro(empleado, funciones, adicionales);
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
