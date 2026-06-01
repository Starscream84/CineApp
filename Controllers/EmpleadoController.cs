using System;
using CineApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineApp.Controllers
{
    public class EmpleadoController
    {
        private List<Empleado> empleados;

        public EmpleadoController(List<Empleado> empleados)
        {
            this.empleados = empleados;
        }
        public Empleado AccesoEmpleado(string nombre, string contrasena) 
        {
            foreach (Empleado e in empleados)
            {
                if(e.Nombre == nombre && e.Contrasena == contrasena)
                {
                    return e;
                }
            }
            return null;
        }
    }
}
