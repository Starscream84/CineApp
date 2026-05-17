namespace CineApp.Models
{
    public class Funcion
    {
        public Pelicula Pelicula { get; set; }
        public Sala Sala { get; set; }
        public DateTime Horario { get; set; }
        public double Precio { get; set; }
        public int AsientosDisponibles { get; set; }

        public Funcion(Pelicula pelicula, Sala sala, DateTime horario, double precio)
        {
            Pelicula = pelicula; 
            Sala = sala;
            Horario = horario; 
            Precio = precio;
            AsientosDisponibles = sala.Capacidad;
        }

        public bool HayLugares(int cantidad) => AsientosDisponibles >= cantidad;
        public void ReservarAsientos(int cantidad) => AsientosDisponibles -= cantidad;

        public override string ToString() =>
            $"{Pelicula.Nombre} | Sala {Sala.Numero} | {Horario:dd/MM/yyyy HH:mm} | ${Precio:F2} | Lugares: {AsientosDisponibles}";
    }
}
