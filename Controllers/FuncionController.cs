using CineApp.Interfaces;
using CineApp.Models;
using CineApp.Views;

namespace CineApp.Controllers
{
    public class FuncionController : IReportable
    {
        private readonly IRepository<Funcion> _repo;
        private readonly IRepository<Pelicula> _repoPeliculas;
        private readonly IRepository<Sala> _repoSalas;

        public FuncionController(IRepository<Funcion> repo, IRepository<Pelicula> repoPeliculas, IRepository<Sala> repoSalas)
        {
            _repo = repo;
            _repoPeliculas = repoPeliculas;
            _repoSalas = repoSalas;
        }

        public string Listar()
        {
            string resultado = "";
            foreach (Funcion f in _repo.LeerTodos())
            {
                resultado += f.ToString() + "\n";
            }
            return resultado;
        }

        public Funcion BuscarPorId(int id) => _repo.BuscarPorId(id);

        public void Actualizar(Funcion funcion) => _repo.Actualizar(funcion);
        public string Buscar(string nombre)
        {
            

            foreach(Funcion f in _repo.LeerTodos())
            {
                if(f.Pelicula != null && f.Pelicula.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return f.ToString();
                }
            }
            return "Funcion no encontrada.";
        }

        public bool VerificarDisponibilidad(int id)
        {
            foreach(Funcion f in _repo.LeerTodos())
            {
                if(f.Id == id)
                {
                    return f.EntradasDisponibles > 0;
                }
            }
            return false;
        }

        public void FuncionesMenu()
        {
            int opcion = 0;
            FuncionView view = new FuncionView(this);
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
                    case 3:
                        view.MostrarDisponibilidad();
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
