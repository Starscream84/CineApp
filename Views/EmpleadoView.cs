using CineApp.Controllers;
using CineApp.Models;

namespace CineApp.Views
{
    public class EmpleadoView
    {
        private EmpleadoController controller;
        public EmpleadoView(List<Empleado>empleados)
        {
            controller = new EmpleadoController(empleados);
        }

        public Empleado MostrarAcceso()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Contraseña: ");
            string contrasena = Console.ReadLine();

            return controller.AccesoEmpleado(nombre, contrasena);
        }
    }
}
