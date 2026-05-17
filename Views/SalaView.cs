using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public static class SalaView
    {
        public static void MostrarLista(List<Sala> salas)
        {
            Console.WriteLine("\n--- Salas ---");
            if (!salas.Any()) { Console.WriteLine("No hay salas cargadas."); return; }
            foreach (var s in salas) Console.WriteLine(s);
        }

        public static void MenuSalas(SalaController ctrl)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- SALAS ---");
                Console.WriteLine("1. Agregar  2. Listar  0. Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Número: "); int.TryParse(Console.ReadLine(), out int num);
                        Console.Write("Capacidad: "); int.TryParse(Console.ReadLine(), out int cap);
                        Console.Write("Tipo (2D/3D/4DX): "); var tipo = Console.ReadLine() ?? "2D";
                        ctrl.Agregar(num, cap);
                        break;
                    case "2":
                        MostrarLista(ctrl.Listar());
                        break;
                    case "0": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }
    }
}
