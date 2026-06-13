using CineApp.Controllers;
using CineApp.Models;
using CineApp.Views;
using CineApp.Utils;

class Program
{
    static void Main(string[] args)
    {
        var repoEmpleados = new JsonRepository<Empleado>("empleados");
        var repoPeliculas = new JsonRepository<Pelicula>("peliculas");
        var repoSalas = new JsonRepository<Sala>("salas");
        var repoFunciones = new JsonRepository<Funcion>("funciones");
        var repoAdicionales = new JsonRepository<Adicional>("adicionales");
        var repoVentas = new JsonRepository<Venta>("ventas");

        var ctrlEmpleado = new EmpleadoController(repoEmpleados);
        var ctrlPelicula = new PeliculaController(repoPeliculas);
        var ctrlSala = new SalaController(repoSalas);
        var ctrlFunciones = new FuncionController(repoFunciones);
        var ctrlAdicionales = new AdicionalController(repoAdicionales);
        var ctrlVentas = new VentaController(repoVentas);

        CineView cineView = new CineView();
        cineView.CineAcceso();

        Console.ReadKey();
    }
}






