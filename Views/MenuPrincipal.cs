namespace CineApp.Views
{
    public static class MenuPrincipal
    {
        public static void Mostrar()
        {
            Console.WriteLine("\n========= SISTEMA CINE =========");
            Console.WriteLine("1. Gestionar películas");
            Console.WriteLine("2. Gestionar salas");
            Console.WriteLine("3. Gestionar funciones");
            Console.WriteLine("4. Vender entradas");
            Console.WriteLine("5. Ver ventas");
            Console.WriteLine("6. Gestionar empleados");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
        }
    }
}
