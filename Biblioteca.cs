using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Biblioteca
    {
         private List<Livro> catalogo;
        public List<Emprestimo> Emprestimos { get; set; }
        private List<Usuario> usuarios;
         List<Funcionario> funcionarios;

        public Biblioteca()
        {
            catalogo = new List<Livro>();
            usuarios = new List<Usuario>();
            funcionarios = new List<Funcionario>();
            Emprestimos = new List<Emprestimo>();
        }

        public void AdicionarLivro(Livro livro)
        {
            catalogo.Add(livro);
        }

        public void RegistrarUsuario(Usuario usuario)
        {
            usuarios.Add(usuario);
        }

        public void ContratarFuncionario(Funcionario funcionario)
        {
            funcionarios.Add(funcionario);
        }

        public void MostrarCatalogo()
        {
            foreach (var l in catalogo)
            {
                l.ExibirInformacoes();
            }
        }
    }
}