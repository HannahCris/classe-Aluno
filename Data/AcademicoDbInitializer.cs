using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Data
{
    public class AcademicoDbInitializer
    {
        public static void Initialize(AcademicoContext context)
        {
            // Aplica as migrações pendentes (add-migration inicial / update-database)
            context.Database.Migrate();

            if (!context.Alunos.Any())
            {
                context.Alunos.Add(new Aluno
                {
                    Nome = "AlunoTeste", Email = "alunoTeste@mail.com", Telefone = "999999999",
                    Endereco = "Rua Teste", Complemento = "Casa", Bairro = "Bairro Teste",
                    Municipio = "Municipio Teste", Uf = "UF", Cep = "99999999"
                });
                context.SaveChanges();
            }

            if (!context.Instituicoes.Any())
            {
                context.Instituicoes.Add(new Instituicao { Nome = "Instituicao Teste", Endereco = "Rua Teste, 100" });
                context.SaveChanges();
            }
        }
    }
}
