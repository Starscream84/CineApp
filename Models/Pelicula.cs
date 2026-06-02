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
            Lista.Add(new Pelicula(1, "Duna: Parte 2", "Ciencia Ficción", 166, "+13", "Español", 2024));
            Lista.Add(new Pelicula(2, "Kung Fu Panda 4", "Animación", 94, "ATP", "Español", 2024));
            Lista.Add(new Pelicula(3, "Godzilla vs Kong 2", "Acción", 115, "+13", "Español", 2024));
            Lista.Add(new Pelicula(4, "Inside Out 2", "Animación", 100, "ATP", "Español", 2024));
            Lista.Add(new Pelicula(5, "Deadpool y Wolverine", "Acción", 128, "+16", "Español", 2024));
            Lista.Add(new Pelicula(6, "El Planeta de los Simios", "Ciencia Ficción", 145, "+13", "Español", 2024));
            Lista.Add(new Pelicula(7, "Alien: Romulus", "Terror", 119, "+16", "Español", 2024));
            Lista.Add(new Pelicula(8, "Beetlejuice Beetlejuice", "Comedia", 104, "+13", "Español", 2024));
            Lista.Add(new Pelicula(9, "Transformers One", "Animación", 104, "ATP", "Español", 2024));
            Lista.Add(new Pelicula(10, "Joker: Folie à Deux", "Drama", 138, "+16", "Español", 2024));
        }


        public override string ToString() =>
            $"[{Id}] {Nombre} | {Genero} | {Duracion} min | {Clasificacion} | {Idioma} | ({Anio})";

    }
}
