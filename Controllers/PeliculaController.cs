using CineApp.Models;
using CineApp.Interfaces;
using CineApp.Views;

namespace CineApp.Controllers
{
    public class PeliculaController : IReportable
    {
        private readonly IRepository<Pelicula> _repo;

        public PeliculaController(IRepository<Pelicula> repo)
        {
            _repo = repo;
        }

        public string Listar()
        {
            List<Pelicula> peliculas = _repo.LeerTodos();

            string resultado = "";
            foreach(Pelicula p in peliculas)
            {
                resultado += p.ToString() + "\n";
            }
            return resultado;
        }

        public string Buscar(string nombre)
        {
            List<Pelicula> peliculas = _repo.LeerTodos();

            foreach (Pelicula p in peliculas)
            {
                if(p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return p.ToString();
                }
            }
            return " Pelicula no encontrada";
        }

        public void PeliculasMenu()
        {
            int opcion = 0;
            PeliculaView view = new PeliculaView(this);

            do
            {
                opcion = view.MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        view.MostrarListado();
                        break;
                    case 2:
                        view.MostrarBusqueda();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
