using CineApp.Models;

namespace CineApp.Controllers
{
    public class PeliculaController
    {
        private List<Pelicula> _peliculas = new();

        public void Agregar(int id, string nombre, string genero, int duracion, string clasificacion, string idioma, int anio)
        {
            var p = new Pelicula(id, nombre, genero, duracion, clasificacion, idioma, anio);
            _peliculas.Add(p);
            Console.WriteLine($"Película '{nombre}' agregada.");
        }

        public List<Pelicula> Listar() => _peliculas;

        public Pelicula? Buscar(string nombre) =>
            _peliculas.FirstOrDefault(p => p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

    }
}
