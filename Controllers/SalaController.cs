using CineApp.Models;
using CineApp.Views;
using CineApp.Interfaces;

namespace CineApp.Controllers
{
    public class SalaController
    {
        private readonly IRepository<Sala> _repo;
        private List<Sala> salas;

        public SalaController(IRepository<Sala> repo)
        {
            _repo = repo;
            salas = _repo.LeerTodos();
        }

        public string VerSala()
        {
            string resultado = "";
            foreach(Sala s in salas)
            {
                resultado += s.ToString() + "\n";
            }
            return resultado;
        }

        public void VerificarDisponibilidad(int id)
        {
            foreach(Sala s in salas)
            {
                if(s.Id == id)
                {
                    s.Disponible = !s.Disponible;
                    return;
                }
            }
        }

        public void SalasMenu()
        {
            int opcion = 0;
            SalaView view = new SalaView(this);

            do
            {
                opcion = view.MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        view.MostrarSalas();
                        break;
                    case 2:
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
