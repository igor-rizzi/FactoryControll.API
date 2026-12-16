using System.Net;
using System.Net.Http.Json;
using FactoryControll.IntegrationTests.Infraestrutura;

namespace FactoryControll.IntegrationTests.Cenarios;

[Collection(ApiCollection.Nome)]
public class CargosTests(FactoryControllApiFactory api) : ApiTestBase(api)
{
    [Fact]
    public async Task Crud_completo_segue_o_contrato_rest()
    {
        var admin = await ClienteAdminAsync();
        var nome = Unico("Analista");

        var criacao = await admin.PostAsJsonAsync("/api/cargos", new { nome, descricao = "Analisa" }, Json, Ct);
        var criado = await LerJsonAsync(criacao, HttpStatusCode.Created);
        var id = criado.GetProperty("id").GetInt64();
        Assert.Equal($"/api/cargos/{id}", criacao.Headers.Location?.AbsolutePath);

        var obtido = await LerJsonAsync(await admin.GetAsync($"/api/cargos/{id}", Ct), HttpStatusCode.OK);
        Assert.Equal(nome, obtido.GetProperty("nome").GetString());

        var novoNome = Unico("Analista Sênior");
        var atualizado = await LerJsonAsync(
            await admin.PutAsJsonAsync($"/api/cargos/{id}", new { nome = novoNome, descricao = "Analisa mais" }, Json, Ct),
            HttpStatusCode.OK);
        Assert.Equal(novoNome, atualizado.GetProperty("nome").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/cargos/{id}", Ct)).StatusCode);

        var removido = await admin.GetAsync($"/api/cargos/{id}", Ct);
        Assert.Equal(HttpStatusCode.NotFound, removido.StatusCode);
        Assert.Equal("application/problem+json", removido.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Listagem_paginada_devolve_total_e_respeita_tamanho_da_pagina()
    {
        var admin = await ClienteAdminAsync();
        for (var i = 0; i < 3; i++)
            await CriarAsync(admin, "/api/cargos", new { nome = Unico("Paginado"), descricao = "x" });

        var pagina = await LerJsonAsync(await admin.GetAsync("/api/cargos?pagina=1&tamanhoPagina=2", Ct), HttpStatusCode.OK);

        var total = pagina.GetProperty("total").GetInt32();
        Assert.True(total >= 3);
        Assert.Equal(2, pagina.GetProperty("itens").GetArrayLength());
        Assert.Equal(1, pagina.GetProperty("pagina").GetInt32());
        Assert.Equal((total + 1) / 2, pagina.GetProperty("totalPaginas").GetInt32());
    }

    [Fact]
    public async Task Tamanho_de_pagina_acima_do_limite_retorna_400()
    {
        var admin = await ClienteAdminAsync();

        var resposta = await admin.GetAsync("/api/cargos?pagina=1&tamanhoPagina=1000", Ct);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Validacao_do_fluent_validation_retorna_400_com_erros_por_campo()
    {
        var admin = await ClienteAdminAsync();

        var resposta = await admin.PostAsJsonAsync("/api/cargos", new { nome = "", descricao = "x" }, Json, Ct);

        var problema = await LerJsonAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(problema.GetProperty("errors").TryGetProperty("nome", out _));
    }

    [Fact]
    public async Task Nome_duplicado_retorna_409()
    {
        var admin = await ClienteAdminAsync();
        var nome = Unico("Duplicado");
        await CriarAsync(admin, "/api/cargos", new { nome, descricao = "x" });

        var resposta = await admin.PostAsJsonAsync("/api/cargos", new { nome, descricao = "y" }, Json, Ct);

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task Usuario_sem_permissao_de_administracao_recebe_403()
    {
        var admin = await ClienteAdminAsync();
        var (_, _, analista) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");

        var resposta = await analista.GetAsync("/api/cargos", Ct);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task Cadastros_de_funcao_e_tipo_de_despesa_usam_o_mesmo_contrato()
    {
        var admin = await ClienteAdminAsync();

        var funcaoId = await CriarAsync(admin, "/api/funcoes", new { nome = Unico("Operador"), descricao = "Opera" });
        var tipoId = await CriarAsync(admin, "/api/tipos-despesa", new { descricao = Unico("Transporte") });

        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/funcoes/{funcaoId}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/tipos-despesa/{tipoId}", Ct)).StatusCode);
    }
}
