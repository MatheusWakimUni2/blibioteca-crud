
using Dapper;
using BibliotecaCRUD.Models;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaCRUD.Repositories
{
    public class LivroRepository : IRepository<Livro>
    {
        public void Inserir(Livro livro)
        {
            using(var con = Conexao.GetConnection())
            {
                string sql = "INSERT INTO Livro VALUES (@Titulo, @CategoriaId, @AutorId)";
                con.Execute(sql, livro);
            }
        }

        public void Editar(Livro livro)
        {
            using(var con = Conexao.GetConnection())
            {
                string sql = "UPDATE Livro SET Titulo=@Titulo WHERE Id=@Id";
                con.Execute(sql, livro);
            }
        }

        public void Deletar(int id)
        {
            using(var con = Conexao.GetConnection())
            {
                con.Execute("DELETE FROM Livro WHERE Id=@id", new { id });
            }
        }

        public List<Livro> Listar()
        {
            using(var con = Conexao.GetConnection())
            {
                return con.Query<Livro>("SELECT * FROM Livro").ToList();
            }
        }
    }
}
