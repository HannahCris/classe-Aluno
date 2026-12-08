using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Aluno
    {
        public int AlunoID { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; }

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Telefone { get; set; }

        [StringLength(150)]
        public string Endereco { get; set; }

        [StringLength(50)]
        public string Complemento { get; set; }

        [StringLength(80)]
        public string Bairro { get; set; }

        [StringLength(80)]
        public string Municipio { get; set; }

        [StringLength(2)]
        public string Uf { get; set; }

        [StringLength(10)]
        public string Cep { get; set; }
    }
}
