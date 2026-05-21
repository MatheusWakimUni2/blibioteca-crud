
using System.Collections.Generic;

namespace BibliotecaCRUD.Repositories
{
    public interface IRepository<T>
    {
        void Inserir(T obj);
        void Editar(T obj);
        void Deletar(int id);
        List<T> Listar();
    }
}
