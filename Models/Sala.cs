namespace CineApp.Models
{
    public class Sala
    {
        public static List<Sala> Lista = new();
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public bool Disponible { get; set; }

        public Sala(int numero, int capacidad)
        {
            Numero = numero; Capacidad = capacidad;
            Disponible = true;
        }

        public static void VerSalas()
        {
            Lista.Add(new Sala(1, 230));
            Lista.Add(new Sala(2, 230));
            Lista.Add(new Sala(3, 230));
            Lista.Add(new Sala(4, 230));
            Lista.Add(new Sala(5, 230));
            Lista.Add(new Sala(6, 230));
        }

        public bool VerificarDisponibilidad() => Disponible;

        public override string ToString() =>
            $"Sala {Numero} | Cap: {Capacidad} | {(Disponible ? "Disponible" : "Ocupada")}";
    }
}
