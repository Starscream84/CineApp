namespace CineApp.Models
{
    public class Funcion
    {
        public int Id { get; set; }
        public Pelicula Pelicula { get; set; }
        public Sala Sala { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime Horario { get; set; }
        public double Precio { get; set; }
        public int EntradasDisponibles { get; set; }

        public Funcion(int id, Pelicula pelicula, Sala sala, DateTime fecha, DateTime horario, double precio, int entradasDisponibles)
        {
            Id = id;
            Pelicula = pelicula; 
            Sala = sala;
            Fecha = fecha;
            Horario = horario; 
            Precio = precio;
            EntradasDisponibles = entradasDisponibles;
        }

        public override string ToString() =>
            $" {Id, -4} {Pelicula.Nombre, -25} {Sala.Numero, -4} {Horario:dd/MM/yyyy HH:mm} {" ",-15} ${Precio:F2} {" ",-10} {EntradasDisponibles, -15}";
    }
}
