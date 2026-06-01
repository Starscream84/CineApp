using CineApp.Models;
using CineApp.Interfaces;
using CineApp.Views;

namespace CineApp.Controllers
{
    public class PeliculaController : IReportable
    {
        private List<Pelicula> peliculas;

        public PeliculaController(List<Pelicula> peliculas)
        {
            this.peliculas = peliculas;
        }

        public string Listar()
        {
            string resultado = "";
            foreach(Pelicula p in peliculas)
            {
                resultado += p.ToString() + "\n";
            }
            return resultado;
        }

        public string Buscar(string nombre)
        {
            
            foreach(Pelicula p in peliculas)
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

            do
            {
                opcion = new PeliculaView(peliculas).MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        new PeliculaView(peliculas).MostrarListado();
                        break;
                    case 2:
                        new PeliculaView(peliculas).MostrarBusqueda();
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
