namespace CineApp.Models
{
    public class Entrada
    {
        public Funcion Funcion { get; set; }
        public int Cantidad { get; set; }
        public string Asiento { get; set; }
        public double PrecioEntrada { get; set; }
        public double Total => Cantidad * PrecioEntrada;

        public Entrada(Funcion funcion, int cantidad, string asiento)
        {
            Funcion = funcion; 
            Cantidad = cantidad;
            Asiento = asiento; 
            PrecioEntrada = funcion.Precio;
        }

        public override string ToString() =>
            $"Entrada #{Funcion.Pelicula.Nombre} | Asiento: {Asiento} | x{Cantidad} | Total: ${Total:F2}";
    }
}
