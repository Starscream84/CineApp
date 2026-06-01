namespace CineApp.Models
{
    public class Pelicula
    {
        public static List<Pelicula> Lista = new();

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Genero { get; set; }
        public int Anio { get; set; }
        public int Duracion { get; set; }
        public string Idioma { get; set; }
        public string Clasificacion { get; set; }
        public List<Pelicula> Peliculas { get; set; }
        

        public Pelicula(int id, string nombre, string genero, int duracion, string clasificacion, string idioma, int anio)
        {
            Id = id;
            Nombre = nombre; 
            Genero = genero;
            Anio = anio;
            Duracion = duracion;
            Idioma = idioma;
            Clasificacion = clasificacion;
            Peliculas = new List<Pelicula>();   
        }

        public static void CargarDatos()
        {
            
        }


        public override string ToString() =>
            $"[{Id}] {Nombre} | {Genero} | {Duracion} min | {Clasificacion} | {Idioma} | ({Anio})";
    }
}
