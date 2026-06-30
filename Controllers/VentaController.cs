using CineApp.Models;
using CineApp.Views;
using CineApp.Interfaces;

namespace CineApp.Controllers
{
    public class VentaController
    {
        private readonly IRepository<Venta> _repo;
        private readonly FuncionController _funcionController;
        private readonly AdicionalController _adicionalController;
        public VentaController(IRepository<Venta> repo, FuncionController funcionController, AdicionalController adicionalController)
        {
            _repo = repo;
            _funcionController = funcionController;
            _adicionalController = adicionalController;
        }

        public void CalcularTotal(Venta venta)
        {
            venta.Subtotal = 0;
            foreach (Entrada e in venta.Entradas)
                venta.Subtotal += e.Total;
            foreach (Adicional a in venta.Adicionales)
                venta.Subtotal += a.Total;
            venta.Total = venta.Subtotal;
        }

        public void RegistrarVenta(Venta venta)
        {
            _repo.Agregar(venta);
        }

        public Funcion BuscarFuncion(int idFuncion) => _funcionController.BuscarPorId(idFuncion);

        public Adicional BuscarAdicional(int idAdicional) => _adicionalController.BuscarPorId(idAdicional);
       
        public Venta CrearVentaConEntrada(Empleado empleado, Funcion funcion, int cantidad)
        {
            Venta venta = new Venta(0, empleado);
            Entrada entrada = new Entrada(1, funcion, cantidad);

            funcion.EntradasDisponibles -= cantidad;
            _funcionController.Actualizar(funcion);

            venta.Entradas.Add(entrada);
            return venta;
        }

        public void AgregarAdicional(Venta venta, Adicional adicional)
        {
            if(adicional != null)
            {
                venta.Adicionales.Add(adicional);
            }
        }

        public string ListarFunciones() => _funcionController.Listar();
        public string ListarAdicionales() => _adicionalController.Listar();

        public void VentasMenu(Empleado empleado)
        {
            int opcion;
            VentaView view = new VentaView(this);

            do
            {
                opcion = view.VentaMenu();

                switch (opcion)
                {
                    case 1:
                        view.MostrarRegistro(empleado);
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
