using System;
using CineApp.Models;
using CineApp.Interfaces;
using CineApp.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class EmpleadoController
    {
        private readonly IRepository<Empleado> _repo;

        public EmpleadoController(IRepository<Empleado> repo)
        {
            _repo = repo;
        }

        public Empleado BuscarEmpleado(string nombre) 
        {
            List<Empleado> empleados = _repo.LeerTodos();

            return empleados.FirstOrDefault(e =>
             e.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }
        

        public Empleado AccesoEmpleado(string nombre, string contrasena)
        {
            Empleado empleado = BuscarEmpleado(nombre);
            if(empleado != null && empleado.Contrasena == contrasena)
            {
                return empleado;
            }
            return null;
        }
    }
}
