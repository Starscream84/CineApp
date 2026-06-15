using CineApp.Controllers;
using CineApp.Models;
using CineApp.Views;
using CineApp.Utils;

class Program
{
    static void Main(string[] args)
    {
        var repoEmpleados = new JsonRepository<Empleado>("empleados.json");
        var repoPeliculas = new JsonRepository<Pelicula>("peliculas.json");
        var repoSalas = new JsonRepository<Sala>("salas.json");
        var repoFunciones = new JsonRepository<Funcion>("funciones.json");
        var repoAdicionales = new JsonRepository<Adicional>("adicionales.json");
        var repoVentas = new JsonRepository<Venta>("ventas.json");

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






