using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Entrada : IEntidad
    {
        public int Id { get; set; }
        public Funcion Funcion { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public double Total { get; set; }

        public Entrada(int id, Funcion funcion, int cantidad)
        {
            Id = id;
            Funcion = funcion; 
            Cantidad = cantidad;
            Precio = funcion.Precio;
            Total = Precio * Cantidad;
        }

        public override string ToString() =>
            $"Entrada #[{Id}]{Funcion.Pelicula.Nombre} | x{Cantidad} | Total: ${Total:F2}";
    }
}
