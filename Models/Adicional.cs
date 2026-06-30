using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Adicional : IEntidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Cantidad { get; set; }
        public string Categoria { get; set; }
        public double Total => Precio * Cantidad;

        public Adicional(int id, string nombre, double precio, int cantidad, string categoria)
        {
            Id = id;
            Nombre = nombre; 
            Precio = precio;
            Cantidad = cantidad; 
            Categoria = categoria;
        }

        public override string ToString() =>
            $"{Id} {Nombre} {Cantidad} ${Precio:F2} {Categoria}";
    }
}
