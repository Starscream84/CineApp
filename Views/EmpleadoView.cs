using CineApp.Controllers;
using CineApp.Models;
using CineApp.Interfaces;
using CineApp.Utils;

namespace CineApp.Views
{
    public class EmpleadoView
    {
        private EmpleadoController controller;
        public EmpleadoView(IRepository<Empleado> repo)
        {
            controller = new EmpleadoController(repo);
        }

        public Empleado MostrarAcceso()
        {
            while (true)
            {
                Console.Write("\n Nombre: ");
                string nombre = Console.ReadLine().ToLower();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine(" Usuario no puede estar vacio");
                    Console.WriteLine();
                    continue;
                }

                Empleado empleadoExistente = controller.BuscarEmpleado(nombre);
                if (empleadoExistente == null)
                {
                    Console.WriteLine(" Usuario no existe");
                    Console.WriteLine(" Intente nuevamente");
                    continue;
                }

                // 2. Usuario existe, solicitar contraseña
                Console.Write(" Contraseña: ");
                string contrasena = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine(" Contraseña no puede estar vacia");
                    Console.WriteLine();
                    continue;
                }

                // 3. Validad contraseña
                Empleado empleado = controller.AccesoEmpleado(nombre, contrasena);

                if (empleado != null)
                {
                    return empleado;
                }

                // Si contraseña es incorrecta
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Contraseña incorrecta, intente nuevamente...");
                Console.ResetColor();
                Console.WriteLine();
            }
        }
    }
}