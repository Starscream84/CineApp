using CineApp.Models;

namespace CineApp.Controllers
{
    public class FuncionController
    {
        private List<Funcion> _funciones = new();

        public void Agregar(Pelicula pelicula, Sala sala, DateTime horario, double precio)
        {
            if (!sala.VerificarDisponibilidad())
            {
                Console.WriteLine("La sala no está disponible.");
                return;
            }
            var f = new Funcion(pelicula, sala, horario, precio);
            _funciones.Add(f);
            Console.WriteLine($"Función agregada: {pelicula.Nombre} en Sala {sala.Numero}.");
        }

        public List<Funcion> Listar() => _funciones;

        public List<Funcion> BuscarPorPelicula(string nombre) =>
            _funciones.Where(f => f.Pelicula.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
