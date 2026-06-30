using CineApp.Interfaces;

namespace CineApp.Models
{
    public class Venta : IEntidad
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public Empleado Empleado { get; set; }
        public double Subtotal { get; set; }
        public double Total { get; set; }
        public List<Entrada> Entradas { get; set; }
        public List<Adicional> Adicionales { get; set; }
        public Pago Pago { get; set; }

        public Venta(int id, Empleado empleado)
        {
            Id = id;
            Fecha = DateTime.Now; 
            Empleado = empleado;
            Entradas = new List<Entrada>();
            Adicionales = new List<Adicional>();
            Subtotal = 0;
            Total = 0;
        }

        public override string ToString() =>
            $"{Id} Venta - {Fecha:dd/MM/yyyy HH:mm} - Empleado: {Empleado.Nombre} - Total: {Total}";
    }
}
