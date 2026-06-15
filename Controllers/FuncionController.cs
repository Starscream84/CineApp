using CineApp.Interfaces;
using CineApp.Models;
using CineApp.Views;

namespace CineApp.Controllers
{
    public class FuncionController : IReportable
    {
        private readonly IRepository<Funcion> _repo;
        private List<Funcion> funciones;

        public FuncionController(IRepository<Funcion> repo)
        {
            _repo = repo;
            funciones = _repo.LeerTodos();
        }

        public string Listar()
        {
            string resultado = "";
            foreach (Funcion f in funciones)
            {
                resultado += f.ToString() + "\n";
            }
            return resultado;
        }

        public string Buscar(string nombre)
        {
            

            foreach(Funcion f in funciones)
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
            foreach(Funcion f in funciones)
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
