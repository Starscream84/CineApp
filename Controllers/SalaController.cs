using CineApp.Models;

namespace CineApp.Controllers
{
    public class SalaController
    {
        private List<Sala> _salas = new();

        public void Agregar(int numero, int capacidad)
        {
            _salas.Add(new Sala(numero, capacidad));
            Console.WriteLine($"Sala {numero} agregada.");
        }

        public List<Sala> Listar() => _salas;

        public Sala? Buscar(int numero) =>
            _salas.FirstOrDefault(s => s.Numero == numero);
    }
}
