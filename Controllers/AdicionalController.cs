using CineApp.Interfaces;
using CineApp.Models;
using CineApp.Views;
using System;
namespace CineApp.Controllers
{
    public class AdicionalController : IReportable
    {
        private readonly IRepository<Adicional> _repo;

        public AdicionalController(IRepository<Adicional> repo)
        {
            _repo = repo;
        }

        public string Listar()
        {
            List<Adicional> adicional = _repo.LeerTodos();

            string resultado = "";
            foreach (Adicional a in adicional)
            {
                resultado += a.ToString() + "\n";
            }
            return resultado;
        }

        public Adicional BuscarPorId(int id) => _repo.BuscarPorId(id);
        public string Buscar(string nombre)
        {
            List<Adicional> adicional = _repo.LeerTodos();

            foreach (Adicional a in adicional)
            {
                if (a.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return a.ToString();
                }
            }
            return " Producto no encontrado";
        }

        public void AdicionalesMenu()
        {
            int opcion = 0;
            AdicionalView view = new AdicionalView(this);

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
