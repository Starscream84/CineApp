namespace CineApp.Models
{
    public class Adicionales
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Cantidad { get; set; }
        public string Categoria { get; set; }
        public double Total => Precio * Cantidad;

        public Adicionales(string nombre, double precio, int cantidad, string categoria)
        {
            Nombre = nombre; 
            Precio = precio;
            Cantidad = cantidad; 
            Categoria = categoria;
        }

        public override string ToString() =>
            $"{Nombre} x{Cantidad} | ${Total:F2} [{Categoria}]";
    }
}
