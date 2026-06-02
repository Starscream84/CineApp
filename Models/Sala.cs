namespace CineApp.Models
{
    public class Sala
    {
        public int Id { get; set; }

        public static List<Sala> Lista = new();
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public bool Disponible { get; set; }


        public Sala(int id, int numero, int capacidad)
        {
            Id = id;  
            Numero = numero; 
            Capacidad = capacidad;
            Disponible = true;
        }

        public bool VerificarDisponibilidad() => Disponible;

        public override string ToString() =>
            $" {Id} Sala {Numero} | Capacidad: {Capacidad} | Disponible: {Disponible}";
    }
}
