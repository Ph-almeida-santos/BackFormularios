using System.ComponentModel.DataAnnotations;

namespace WebApi.Model
{
    public class FormularioCliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public string Empresa { get; set; }

        public string Email { get; set; }
        public int Telefone { get; set; }

        public string Categoria { get; set; }

        public string Descricao { get; set; }

        public DateTime DataCriacao { get; set; }

        public string NumeroProtocolo { get; set; } = string.Empty;

        public FormularioCliente(string nome, string empresa, string email, int telefone, string categoria, string descricao)
        {
            Nome = nome;
            Empresa = empresa;
            Email = email;
            Telefone = telefone;
            Categoria = categoria;
            Descricao = descricao;
            DataCriacao = DateTime.Now;
        }
    }
}
