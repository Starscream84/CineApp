using CineApp.Interfaces;
using CineApp.Models;
using System;

namespace CineApp.Controllers
{
    public class CineController
    {
        public EmpleadoController Empleados { get; }
        public PeliculaController Peliculas { get; }
        public SalaController Salas { get; }
        public FuncionController Funciones { get; }
        public AdicionalController Adicionales { get; }
        public VentaController Ventas { get; }

        public CineController(
            IRepository<Empleado> repoEmpleados,
            IRepository<Pelicula> repoPeliculas,
            IRepository<Sala> repoSalas,
            IRepository<Funcion> repoFunciones,
            IRepository<Adicional> repoAdicionales,
            IRepository<Venta> repoVentas)
        {
            Empleados = new EmpleadoController(repoEmpleados);
            Peliculas = new PeliculaController(repoPeliculas);
            Salas = new SalaController(repoSalas);
            Funciones = new FuncionController(repoFunciones, repoPeliculas, repoSalas);
            Adicionales = new AdicionalController(repoAdicionales);
            Ventas = new VentaController(repoVentas, Funciones, Adicionales);
        }
    }
}
