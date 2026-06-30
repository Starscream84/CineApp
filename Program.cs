using CineApp.Controllers;
using CineApp.Models;
using CineApp.Views;
using CineApp.Utils;

class Program
{
    static void Main(string[] args)
    {
        // Repositorios
        var repoEmpleados = new JsonRepository<Empleado>("empleados");
        var repoPeliculas = new JsonRepository<Pelicula>("peliculas");
        var repoSalas = new JsonRepository<Sala>("salas");
        var repoFunciones = new JsonRepository<Funcion>("funciones");
        var repoAdicionales = new JsonRepository<Adicional>("adicionales");
        var repoVentas = new JsonRepository<Venta>("ventas");

        // Inyectarlos en Controllers
        var cineController = new CineController(
            repoEmpleados, repoPeliculas, repoSalas, repoFunciones,
            repoAdicionales, repoVentas);

        CineView cineView = new CineView(cineController);
        cineView.CineAcceso();

        Console.ReadKey();
    }
}






