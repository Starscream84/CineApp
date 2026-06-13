using CineApp.Controllers;
using CineApp.Interfaces;
using CineApp.Models;
using CineApp.Utils;

namespace CineApp.Views
{
    public class VentaView
    {
        private VentaController controller;
        private IRepository<Funcion> repoFunciones;
        private IRepository<Adicional> repoAdicionales;


        public VentaView(VentaController controller, IRepository<Funcion> repoFunciones, IRepository<Adicional> repoAdicionales)
        {
            this.controller = controller;
            this.repoFunciones = repoFunciones;
            this.repoAdicionales = repoAdicionales;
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

        public void MostrarRegistro(Empleado empleado, List<Funcion> funciones, List<Adicional> adicionales)
        {
            Console.Clear();
            Console.WriteLine("--- Registrar Venta ---");

            // 1. Elegir funcion
            Console.WriteLine(" Funciones disponibles");
            Console.WriteLine(new FuncionController(repoFunciones).Listar());

            Console.Write("\n Ingrese el ID de la funcion: ");
            int idFuncion = int.Parse(Console.ReadLine());

            Funcion funcion = null;
            foreach (Funcion f in funciones)
            {
                if(f.Id == idFuncion)
                {
                    funcion = f;
                }
            }

            if(funcion == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Funcion no encontrada.");
                Console.ResetColor();
                return;
            }

            // 2. Cantidad de entradas
            Console.Write(" Ingrese cantidad de entradas: ");
            int cantidad = int.Parse(Console.ReadLine());

            // Crear venta y entrada
            Venta venta = new Venta(1, empleado);
            Entrada entrada = new Entrada(1, funcion, cantidad);
            funcion.EntradasDisponibles -= cantidad;
            venta.Entradas.Add(entrada);
            
            // 3. Adicionales
            Console.Write("\n ¿Desea agregar adicionales? (s/n): ");
            if(Console.ReadLine() == "s")
            {
                AdicionalController adicionalController = new AdicionalController(repoAdicionales);
                Console.WriteLine(adicionalController.Listar());

                Console.Write("\n Ingrese el ID del adicional: ");
                int id = int.Parse(Console.ReadLine());

                foreach(Adicional a in adicionales)
                {
                    if(a.Id == id)
                    {
                        venta.Adicionales.Add(a);
                    }
                }
            }

            // 4. Calcular y mostrar total
            controller.CalcularTotal(venta);
            Console.WriteLine("\n --- Resumen ---");
            Console.WriteLine(venta.ToString());

            foreach(Entrada e in venta.Entradas)
            {
                Console.WriteLine(e.ToString());
            }

            foreach(Adicional a in venta.Adicionales)
            {
                Console.WriteLine(a.ToString());
            }

            // 5. Forma de pago
            new PagoView(new Pago(venta, "")).MostrarPago();
            controller.RegistrarVenta(venta);

        }
    }
}
