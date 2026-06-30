using CineApp.Controllers;
using CineApp.Interfaces;
using CineApp.Models;
using CineApp.Utils;

namespace CineApp.Views
{
    public class VentaView
    {
        private readonly VentaController controller;
        

        public VentaView(VentaController controller)
        {
            this.controller = controller;
            
        }
        public int VentaMenu()
        {
            Console.Clear();
            Console.WriteLine("\n  ----------------------");
            Console.WriteLine(" *         Ventas       *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine(" * 1. Registrar venta   *");
            Console.WriteLine(" * 0. Volver            *");
            Console.WriteLine(" *----------------------*");
            Console.WriteLine();
            Console.Write("Opcion: ");
            return int.Parse(Console.ReadLine());
        }

        public void MostrarRegistro(Empleado empleado)
        {
            Console.Clear();
            Console.WriteLine("Registrar Venta");

            Console.WriteLine("Funciones disponibles");
            Console.WriteLine(controller.ListarFunciones());

            Console.Write("\n Ingrese el ID de la funcion: ");
            int idFuncion = int.Parse(Console.ReadLine());

            Funcion funcion = controller.BuscarFuncion(idFuncion);

            if (funcion == null)
            {
                Console.WriteLine("Funcion no encontrada.");
                return;
            }

            Console.Write("Ingrese la cantidad de entradas: ");
            int cantidad = int.Parse(Console.ReadLine());

            Venta venta = controller.CrearVentaConEntrada(empleado, funcion, cantidad);
            

            Console.Write("\n Desea agregar adicionales? (s/n): ");
            if (Console.ReadLine() == "s")
            {
                Console.WriteLine(controller.ListarAdicionales());

                Console.Write("\n Ingrese el ID del adicional: ");
                int id = int.Parse(Console.ReadLine());

                Adicional adicional = controller.BuscarAdicional(id);
                controller.AgregarAdicional(venta, adicional);
            }

            controller.CalcularTotal(venta);
            Console.WriteLine("Resumen");
            Console.WriteLine(venta.ToString());

            foreach (Entrada e in venta.Entradas)
            { 
                Console.WriteLine(e.ToString());
            }

            foreach (Adicional a in venta.Adicionales)
            {
                Console.WriteLine(a.ToString());
            }

            new PagoView(new Pago(venta, "")).MostrarPago();
            controller.RegistrarVenta(venta);
        }
    }
}
