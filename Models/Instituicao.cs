using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Instituicao
    {
        public int InstituicaoID { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; }

        [StringLength(150)]
        public string Endereco { get; set; }
    }
}
