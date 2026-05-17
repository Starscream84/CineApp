using CineApp.Models;

namespace CineApp.Controllers
{
    public class VentaController
    {
        private List<Ventas> _ventas = new();

        // Operación específica del dominio: vender entradas
        public Ventas? VenderEntradas(
            Employed empleado, Funcion funcion, int cantidad, string asiento,
            List<(string nombre, double precio, int qty, string cat)>? adicionales,
            string metodoPago, double montoRecibido = 0,
            string nroTarjeta = "", string banco = "")
        {
            if (!funcion.HayLugares(cantidad))
            {
                Console.WriteLine("No hay suficientes lugares disponibles.");
                return null;
            }

            var venta = new Ventas(empleado);
            venta.Entradas.Add(new Entrada(funcion, cantidad, asiento));
            funcion.ReservarAsientos(cantidad);

            if (adicionales != null)
                foreach (var (nom, precio, qty, cat) in adicionales)
                    venta.Adicionales.Add(new Adicionales(nom, precio, qty, cat));

            double total = venta.CalcularTotal();



            return venta;
        }

        public List<Ventas> Listar() => _ventas;

        public double TotalRecaudado() => _ventas.Sum(v => v.CalcularTotal());
    }
}
