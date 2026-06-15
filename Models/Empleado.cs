namespace CineApp.Models
{
    public class Empleado
    {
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
