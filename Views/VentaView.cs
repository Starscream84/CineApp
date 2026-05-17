using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public static class VentaView
    {
        public static void MostrarLista(List<Ventas> ventas, double totalRecaudado)
        {
            Console.WriteLine("\n--- Ventas ---");
            if (!ventas.Any()) { Console.WriteLine("No hay ventas registradas."); return; }
            foreach (var v in ventas)
                Console.WriteLine($"Venta #{v.Fecha:dd/MM/yyyy HH:mm} | {v.Employed.User} | Total: ${v.CalcularTotal():F2}");
            Console.WriteLine($"\nTotal recaudado: ${totalRecaudado:F2}");
        }

        public static void MenuVentas(VentaController vCtrl, FuncionController fCtrl, Employed empleado)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- VENTAS ---");
                Console.WriteLine("1. Vender entrada  3. Buscar venta  0. Volver");
                Console.WriteLine("2. Ver ventas");
                Console.WriteLine("3. Buscar venta");
                Console.WriteLine("0. Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        
                    case "2":
                        
                    case "3":
                        
                    case "0": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }
    }
}
