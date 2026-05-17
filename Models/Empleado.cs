namespace CineApp.Models
{
    public class Employed
    {
        public static List<Employed> Lista = new();
        public string User { get; private set; }
        public string Password { get; private set; }

        public Employed(string user, string password)
        {
            User = user;
            Password = password;
        }

        public static void VerEmpleados()
        {
            Lista.Add(new Employed("Juan", "12345"));
            Lista.Add(new Employed("Sofia", "123456"));
            Lista.Add(new Employed("Carla", "1234"));
        }

        public bool Acceso(string password) => Password == password;
    }
}
