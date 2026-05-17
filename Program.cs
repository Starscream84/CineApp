using CineApp.Controllers;
using CineApp.Models;
using CineApp.Views;

var peliculaCtrl = new PeliculaController();
var salaCtrl     = new SalaController();
var funcionCtrl  = new FuncionController();

var ventaCtrl    = new VentaController();


// Login
Console.WriteLine("=== SISTEMA DE ADMINISTRACIÓN DE CINE ===");
Console.Write("Contraseña: "); var pass = Console.ReadLine() ?? "";


// Menú principal
bool corriendo = true;
while (corriendo)
{
    MenuPrincipal.Mostrar();
    switch (Console.ReadLine())
    {
        case "1": PeliculaView.MenuPeliculas(peliculaCtrl); break;
        case "2": SalaView.MenuSalas(salaCtrl); break;
        case "3": FuncionView.MenuFunciones(funcionCtrl, peliculaCtrl, salaCtrl); break;
        case "5": VentaView.MostrarLista(ventaCtrl.Listar(), ventaCtrl.TotalRecaudado()); break;
        case "0": corriendo = false; Console.WriteLine("Hasta luego."); break;
        default: Console.WriteLine("Opción inválida."); break;
    }
}
