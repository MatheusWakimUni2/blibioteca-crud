
using System;
using System.Windows.Forms;
using BibliotecaCRUD.Models;
using BibliotecaCRUD.Repositories;

namespace BibliotecaCRUD.Forms
{
    public partial class FormLivro : Form
    {
        LivroRepository repository = new LivroRepository();

        public FormLivro()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtTitulo.Text == "")
                {
                    MessageBox.Show("Digite o título");
                    return;
                }

                Livro livro = new Livro();
                livro.Titulo = txtTitulo.Text;
                livro.CategoriaId = 1;
                livro.AutorId = 1;

                repository.Inserir(livro);

                MessageBox.Show("Livro salvo com sucesso!");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
