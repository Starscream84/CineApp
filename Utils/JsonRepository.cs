using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using CineApp.Interfaces;

namespace CineApp.Utils
{
    public class JsonRepository<T> : IRepository<T> where T : IEntidad
    {
        private readonly string _rutaArchivo;
        public JsonRepository(string nombreArchivo)
        {
            _rutaArchivo = $"../../../Datos/{nombreArchivo}.json";
        }
        
        public List<T> LeerTodos()
        {
            if (!File.Exists(_rutaArchivo)) return new();
            var json = File.ReadAllText(_rutaArchivo);
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(json, opts) ?? new();
        }

        public void GuardarTodos(List<T> items)
        {
            var opts = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(items, opts);
            File.WriteAllText(_rutaArchivo, json);
        }

        public void Agregar(T item) {
            var lista = LeerTodos();

            item.Id = lista.Count > 0 ? lista.Max(e => e.Id) + 1 : 1;

            lista.Add(item);
            Persistir(lista);
        }

        public T? BuscarPorId(int id) => LeerTodos().FirstOrDefault(e => e.Id == id);

        public void Actualizar(T item) {
            var lista = LeerTodos();
            var idx = lista.FindIndex(
                e => e.Id == item.Id);

            if (idx >= 0)
                lista[idx] = item;

            Persistir(lista);
        }

        public void Eliminar(int id) {
            var lista = LeerTodos();
            lista.RemoveAll(e => e.Id == id);

            Persistir(lista);
        }

        private void Persistir(List<T> l)
        {
            var opts = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            File.WriteAllText(_rutaArchivo, JsonSerializer.Serialize(l, opts));
        }
    }
}
