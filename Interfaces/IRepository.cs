using System;

namespace CineApp.Interfaces
{
    public interface IRepository<T> where T : IEntidad
    {
        List<T> LeerTodos();
        void GuardarTodos(List<T> items);

        T? BuscarPorId(int id);
        void Agregar(T item);
        void Actualizar(T item);

        void Eliminar(int id);
    }
}
