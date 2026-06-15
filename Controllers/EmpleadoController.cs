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
        private List<Empleado> empleados;

        public EmpleadoController(IRepository<Empleado> repo)
        {
            _repo = repo;
            empleados = _repo.LeerTodos();
            
        }

        public Empleado BuscarEmpleado(string nombre) 
        {
            foreach (Empleado e in empleados)
            {
                if(e.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return e;
                }
            }
            return null;
        }

        public Empleado AccesoEmpleado(string nombre, string contrasena)
        {
            foreach (Empleado e in empleados)
            {
                if (e.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) && e.Contrasena == contrasena)
                {
                    return e;
                }
            }
            return null;
        }
    }
}
