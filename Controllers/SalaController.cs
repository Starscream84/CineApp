using CineApp.Models;
using CineApp.Views;

namespace CineApp.Controllers
{
    public class SalaController
    {
        private List<Sala> salas;

        public SalaController(List<Sala> salas)
        {
            this.salas = salas;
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

            do
            {
                opcion = new SalaView(salas).MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        new SalaView(salas).MostrarSalas();
                        break;
                    case 2:
                        new SalaView(salas).MostrarDisponibilidad();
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
