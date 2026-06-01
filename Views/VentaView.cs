using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class VentaView
    {
        private VentaController controller;

        public VentaView(List<Venta> ventas)
        {
            controller = new VentaController(ventas);
        }

        public int VentaMenu()
        {
            Console.WriteLine("\n--- Ventas ---");
            Console.WriteLine("1. Registrar venta");
            Console.WriteLine("0. Volver");
            return int.Parse(Console.ReadLine());
        }

        public void MostrarRegistro(Empleado empleado, List<Entrada> entradas, List<Adicional> adicionales)
        {
            Console.WriteLine("--- Registrar Venta ---");

            Venta venta = new Venta(1, empleado);
            
            if(entradas.Count > 0)
            {
                venta.Entradas.Add(entradas[entradas.Count - 1]);
            }
            Console.Write("¿Desea agregar adicionales? (s/n): ");
            if(Console.ReadLine() == "s")
            {
                AdicionalController adicionalController = new AdicionalController(adicionales);
                Console.WriteLine(adicionalController.Listar());

                Console.Write("Ingrese el ID del adicional: ");
                int id = int.Parse(Console.ReadLine());

                foreach(Adicional a in adicionales)
                {
                    if(a.Id == id)
                    {
                        venta.Adicionales.Add(a);
                    }
                }
            }
            controller.CalcularTotal(venta);
            controller.RegistrarVenta(venta);
        }
    }
}
