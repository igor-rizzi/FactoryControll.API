using System.Net;
using FactoryControll.IntegrationTests.Infraestrutura;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryControll.IntegrationTests.Cenarios;

[Collection(ApiCollection.Nome)]
public class InfraestruturaTests(FactoryControllApiFactory api) : ApiTestBase(api)
{
    [Fact]
    public async Task Health_check_responde_saudavel_sem_autenticacao()
    {
        var resposta = await ClienteAnonimo().GetAsync("/health", Ct);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task Seed_cria_os_perfis_com_as_permissoes_esperadas()
    {
        using var escopo = Api.Services.CreateScope();
        var roles = escopo.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var analista = await roles.FindByNameAsync("AnalistaFinanceiro");
        var colaborador = await roles.FindByNameAsync("Colaborador");
        var administrador = await roles.FindByNameAsync("Administrador");

        Assert.NotNull(analista);
        Assert.NotNull(colaborador);
        Assert.NotNull(administrador);

        var permissoesAnalista = (await roles.GetClaimsAsync(analista)).Select(c => c.Value).ToList();
        var permissoesColaborador = (await roles.GetClaimsAsync(colaborador)).Select(c => c.Value).ToList();

        Assert.Contains("Reembolso:Aprovar", permissoesAnalista);
        Assert.DoesNotContain("Reembolso:Aprovar", permissoesColaborador);
        Assert.Contains("Reembolso:Criar", permissoesColaborador);
        Assert.Contains("AcessoTotal", (await roles.GetClaimsAsync(administrador)).Select(c => c.Value));
    }
}
