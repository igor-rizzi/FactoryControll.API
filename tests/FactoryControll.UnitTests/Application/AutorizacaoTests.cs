using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Domain.Entities.Usuarios.Enums;

namespace FactoryControll.UnitTests.Application;

public class AutorizacaoTests
{
    public static TheoryData<TipoUsuario> TiposDeUsuario => new(Enum.GetValues<TipoUsuario>());

    [Theory]
    [MemberData(nameof(TiposDeUsuario))]
    public void Todo_tipo_de_usuario_tem_um_perfil(TipoUsuario tipo) =>
        Assert.Contains(Perfis.DoTipoUsuario(tipo), Perfis.Todos);

    [Fact]
    public void Todo_perfil_tem_permissoes_definidas()
    {
        foreach (var perfil in Perfis.Todos)
            Assert.NotEmpty(Permissoes.PorPerfil[perfil]);
    }

    [Fact]
    public void Permissoes_por_perfil_usam_somente_permissoes_conhecidas()
    {
        var usadas = Permissoes.PorPerfil.Values.SelectMany(p => p);

        Assert.All(usadas, permissao => Assert.Contains(permissao, Permissoes.Todas));
    }

    [Fact]
    public void Colaborador_nao_pode_aprovar_nem_ver_reembolsos_de_outros()
    {
        var permissoes = Permissoes.PorPerfil[Perfis.Colaborador];

        Assert.DoesNotContain(Permissoes.ReembolsoAprovar, permissoes);
        Assert.DoesNotContain(Permissoes.ReembolsoVisualizar, permissoes);
        Assert.DoesNotContain(Permissoes.AcessoTotal, permissoes);
    }
}
