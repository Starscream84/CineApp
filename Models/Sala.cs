using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Sala : IEntidad
    {
        public int Id { get; set; }

        public static List<Sala> Lista = new();
        public string Nombre { get; set; }
        public int Capacidad { get; set; }
        public bool Disponible { get; set; }


        public Sala(int id, string nombre, int capacidad)
        {
            Id = id;  
            Nombre = nombre; 
            Capacidad = capacidad;
            Disponible = true;
        }

        public bool VerificarDisponibilidad() => Disponible;

        public override string ToString() =>
            $" {Id} Sala {Nombre} | Capacidad: {Capacidad} | Disponible: {Disponible}";
    }
}
