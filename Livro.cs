
using System.Collections.Generic;

namespace BibliotecaCRUD.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int CategoriaId { get; set; }
        public int AutorId { get; set; }

        public List<Autor> Autores { get; set; }
    }
}
