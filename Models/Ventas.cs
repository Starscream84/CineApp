using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Ventas : IPagable
    {
        public DateTime Fecha { get; set; }
        public Employed Employed { get; set; }
        public List<Entrada> Entradas { get; set; }
        public List<Adicionales> Adicionales { get; set; }
        public Pagos Pago { get; set; }

        public Ventas(Employed employed)
        {
            Fecha = DateTime.Now; 
            Employed = employed;
            Entradas = new List<Entrada>();
            Adicionales = new List<Adicionales>();
        }

        public double CalcularTotal()
        {
            double subtotal = Entradas.Sum(e => e.Total) + Adicionales.Sum(a => a.Total);
            return subtotal;
        }
    }
}
