using CineApp.Interfaces;

namespace CineApp.Models
{
    public  class Pago : IEntidad
    {
        public int Id { get; set; }
        public double Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }       
        public Venta Venta { get; set; }

        public double Descuento { get; set; }

        public Pago(Venta venta, string metodoPago)
        {
            Venta = venta;
            Monto = venta.Total;
            MetodoPago = metodoPago;
            Estado = "Pendiente"; 
            Fecha = DateTime.Now;
        }

        public bool ProcesarPago()
        {
            if(MetodoPago == "Efectivo")
            {
                Descuento = Monto * 0.10;
                Monto = Monto - Descuento;
            }

            if(Monto > 0)
            {
                Estado = "Pago confirmado";
                return true;
            }
            Estado = "Pago rechazado";
            return false;
        }

        public double ObtenerMonto()
        {
            return Monto;
        }

        public override string ToString() =>
            $"Pago - {MetodoPago} - Monto: {Monto:F2} - Estado: {Estado} - {Fecha:dd/MM/yyyy HH:mm}";
    }
}
