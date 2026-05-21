
using System.Data.SqlClient;

namespace BibliotecaCRUD.Repositories
{
    public class Conexao
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;");
        }
    }
}
