using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using CineApp.Interfaces;

namespace CineApp.Utils
{
    public class JsonRepository<T> : IRepository<T>
    {
        private readonly string _rutaArchivo;
        public JsonRepository(string ruta) => _rutaArchivo = ruta;
        
        public List<T> LeerTodos()
        {
            if (!File.Exists(_rutaArchivo)) return new();
            var json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new();
        }

        public void GuardarTodos(List<T> items)
        {
            var opts = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(items, opts);
            File.WriteAllText(_rutaArchivo, json);
        }
    }
}
