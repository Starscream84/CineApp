using CineApp.Models;
using CineApp.Views;
using CineApp.Interfaces;

namespace CineApp.Controllers
{
    public class VentaController
    {
        private readonly IRepository<Venta> _repo;
        private List<Venta> ventas;
        public VentaController(IRepository<Venta> repo)
        {
            _repo = repo;
            ventas = _repo.LeerTodos();
        }

        public void RegistrarVenta(Venta venta)
        {
            ventas.Add(venta);
            Console.WriteLine(" Venta registrada: " + venta.ToString());
        }

        public void CalcularTotal(Venta venta)
        {
            venta.Subtotal = 0;

            foreach(Entrada e in venta.Entradas)
            {
                venta.Subtotal += e.Total;
            }

            foreach(Adicional a in venta.Adicionales)
            {
                venta.Subtotal += a.Total;
            }

            venta.Total = venta.Subtotal;
            Console.WriteLine(" Total calculado: " + venta.Total);
        }

        public void Guardar()
        {
            _repo.GuardarTodos(ventas);
        }

        public void VentasMenu(Empleado empleado, IRepository<Funcion> repoFunciones, IRepository<Adicional> repoAdicionales)
        {
            int opcion;
            VentaView view = new VentaView(this, repoFunciones, repoAdicionales);

            do
            {
                opcion = view.VentaMenu();

                switch (opcion)
                {
                    case 1:
                        List<Funcion> funciones = repoFunciones.LeerTodos();
                        List<Adicional> adicionales = repoAdicionales.LeerTodos();
                        view.MostrarRegistro(empleado, funciones, adicionales);
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
