using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.Domain.Entities.Usuarios;
using FactoryControll.Domain.Entities.Usuarios.Enums;

namespace FactoryControll.UnitTests.Domain;

public class CadastrosAdministrativosTests
{
    [Fact]
    public void Cargo_remove_espacos_das_extremidades()
    {
        var cargo = new Cargo("  Analista  ", " Analista de sistemas ");

        Assert.Equal("Analista", cargo.Nome);
        Assert.Equal("Analista de sistemas", cargo.Descricao);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Cargo_exige_nome(string nome)
    {
        Assert.Throws<RegraDeNegocioException>(() => new Cargo(nome, "Descrição"));
    }

    [Fact]
    public void Cargo_rejeita_nome_maior_que_o_limite_da_coluna()
    {
        var nome = new string('a', 101);

        Assert.Throws<RegraDeNegocioException>(() => new Cargo(nome, "Descrição"));
    }

    [Fact]
    public void Funcao_atualizada_recebe_os_novos_valores()
    {
        var funcao = new Funcao("Operador", "Opera máquinas");

        funcao.Atualizar("Supervisor", "Supervisiona a linha");

        Assert.Equal("Supervisor", funcao.Nome);
        Assert.Equal("Supervisiona a linha", funcao.Descricao);
    }

    [Fact]
    public void Tipo_de_despesa_exige_descricao()
    {
        Assert.Throws<RegraDeNegocioException>(() => new TipoDespesa(" "));
    }

    [Fact]
    public void Usuario_normaliza_email()
    {
        var usuario = new Usuario("Ana", " Ana@Empresa.com ", TipoUsuario.AnalistaFinanceiro);

        Assert.Equal("ana@empresa.com", usuario.Email);
    }

    [Fact]
    public void Usuario_rejeita_tipo_inexistente()
    {
        Assert.Throws<RegraDeNegocioException>(() => new Usuario("Ana", "ana@empresa.com", (TipoUsuario)99));
    }
}
