using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Empleado : IEntidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Contrasena { get; set; }

        public Empleado()
        {
        }

        public Empleado(string nombre, string contrasena)
        {
            Nombre = nombre;
            Contrasena = contrasena;
        }
    }
}
