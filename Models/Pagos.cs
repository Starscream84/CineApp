namespace CineApp.Models
{
    // Clase abstracta: cerrada para modificación, abierta a extensión (SOLID - O)
    public abstract class Pagos
    {
        public double Monto { get; protected set; }
        public string Estado { get; protected set; }
        public DateTime Fecha { get; set; }

        protected Pagos(double monto)
        {
            Monto = monto;
            Estado = "Pendiente"; Fecha = DateTime.Now;
        }

        public abstract void ProcesarPago();

        public override string ToString() =>
            $"Pago ${Monto:F2} | {Estado} | {Fecha:dd/MM/yyyy HH:mm}";
    }
}
