using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public static class FuncionView
    {
        public static void MostrarLista(List<Funcion> funciones)
        {
            Console.WriteLine("\n--- Funciones ---");
            if (!funciones.Any()) { Console.WriteLine("No hay funciones cargadas."); return; }
            foreach (var f in funciones) Console.WriteLine(f);
        }

        public static void MenuFunciones(FuncionController fCtrl, PeliculaController pCtrl, SalaController sCtrl)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- FUNCIONES ---");
                Console.WriteLine("1. Agregar  2. Listar  3. Buscar por película  0. Volver");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        
                        break;
                    case "2":
                        
                        break;
                    case "3":
                        
                        break;
                    case "0": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }
    }
}
