namespace CineApp.Models
{
    public class Entrada
    {
        public int Id { get; set; }
        public Funcion Funcion { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public string Asiento { get; set; }
        public double Total { get; set; }

        public Entrada(int id, Funcion funcion, int cantidad, string asiento)
        {
            Id = id;
            Funcion = funcion; 
            Cantidad = cantidad;
            Precio = funcion.Precio;
            Asiento = asiento; 
            Total = Precio * Cantidad;
        }

        public override string ToString() =>
            $"Entrada #[{Id}]{Funcion.Pelicula.Nombre} | Asiento: {Asiento} | x{Cantidad} | Total: ${Total:F2}";
    }
}
