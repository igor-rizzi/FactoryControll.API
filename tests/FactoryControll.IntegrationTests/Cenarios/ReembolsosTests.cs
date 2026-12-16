using System.Net;
using System.Net.Http.Json;
using System.Text;
using FactoryControll.IntegrationTests.Infraestrutura;

namespace FactoryControll.IntegrationTests.Cenarios;

[Collection(ApiCollection.Nome)]
public class ReembolsosTests(FactoryControllApiFactory api) : ApiTestBase(api)
{
    private static readonly byte[] PdfFalso = Encoding.ASCII.GetBytes("%PDF-1.4 comprovante de teste");

    private static object NovoReembolso(long tipoDespesaId, long? colaboradorId = null, string contentType = "application/pdf", byte[]? conteudo = null) => new
    {
        colaboradorId,
        tipoDespesaId,
        titulo = "Táxi até o cliente",
        descricao = "Visita técnica",
        valor = 87.50m,
        dataDespesa = "2026-03-09",
        comprovanteNomeArquivo = "recibo.pdf",
        comprovanteContentType = contentType,
        comprovanteConteudo = Convert.ToBase64String(conteudo ?? PdfFalso),
    };

    private async Task<long> CriarTipoDespesaAsync(HttpClient admin) =>
        await CriarAsync(admin, "/api/tipos-despesa", new { descricao = Unico("Transporte") });

    [Fact]
    public async Task Colaborador_solicita_reembolso_sempre_em_seu_proprio_nome_e_pendente()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (colaboradorA, clienteA) = await CriarColaboradorComAcessoAsync(admin);
        var (colaboradorB, _) = await CriarColaboradorComAcessoAsync(admin);

        // Tenta solicitar em nome de outro colaborador e já com status "Pago" (overposting).
        var corpo = new Dictionary<string, object?>
        {
            ["colaboradorId"] = colaboradorB,
            ["tipoDespesaId"] = tipoId,
            ["titulo"] = "Almoço",
            ["descricao"] = "Almoço com cliente",
            ["valor"] = 45.90m,
            ["dataDespesa"] = "2026-03-09",
            ["comprovanteNomeArquivo"] = "nota.pdf",
            ["comprovanteContentType"] = "application/pdf",
            ["comprovanteConteudo"] = Convert.ToBase64String(PdfFalso),
            ["status"] = "Pago",
        };
        var resposta = await clienteA.PostAsJsonAsync("/api/reembolsos", corpo, Json, Ct);

        var criado = await LerJsonAsync(resposta, HttpStatusCode.Created);
        Assert.Equal(colaboradorA, criado.GetProperty("colaboradorId").GetInt64());
        Assert.Equal("PendenteAprovacaoFinanceira", criado.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Colaborador_so_enxerga_os_proprios_reembolsos()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, clienteA) = await CriarColaboradorComAcessoAsync(admin);
        var (_, clienteB) = await CriarColaboradorComAcessoAsync(admin);
        var idDeA = await CriarAsync(clienteA, "/api/reembolsos", NovoReembolso(tipoId));
        var idDeB = await CriarAsync(clienteB, "/api/reembolsos", NovoReembolso(tipoId));

        var listaDeA = await LerJsonAsync(await clienteA.GetAsync("/api/reembolsos?tamanhoPagina=100", Ct), HttpStatusCode.OK);
        var ids = listaDeA.GetProperty("itens").EnumerateArray().Select(i => i.GetProperty("id").GetInt64()).ToList();

        Assert.Contains(idDeA, ids);
        Assert.DoesNotContain(idDeB, ids);
        Assert.Equal(HttpStatusCode.NotFound, (await clienteA.GetAsync($"/api/reembolsos/{idDeB}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await clienteA.DeleteAsync($"/api/reembolsos/{idDeB}", Ct)).StatusCode);
    }

    [Fact]
    public async Task Analista_ve_todos_e_aprova_mas_colaborador_nao_pode_aprovar()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, colaborador) = await CriarColaboradorComAcessoAsync(admin);
        var (_, _, analista) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");
        var id = await CriarAsync(colaborador, "/api/reembolsos", NovoReembolso(tipoId));

        Assert.Equal(HttpStatusCode.Forbidden, (await colaborador.PostAsync($"/api/reembolsos/{id}/aprovar", null, Ct)).StatusCode);

        var lista = await LerJsonAsync(await analista.GetAsync("/api/reembolsos?tamanhoPagina=100", Ct), HttpStatusCode.OK);
        Assert.Contains(id, lista.GetProperty("itens").EnumerateArray().Select(i => i.GetProperty("id").GetInt64()));

        var aprovado = await LerJsonAsync(await analista.PostAsync($"/api/reembolsos/{id}/aprovar", null, Ct), HttpStatusCode.OK);
        Assert.Equal("Aprovado", aprovado.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Reembolso_aprovado_nao_pode_ser_editado_nem_cancelado()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, colaborador) = await CriarColaboradorComAcessoAsync(admin);
        var id = await CriarAsync(colaborador, "/api/reembolsos", NovoReembolso(tipoId));
        await LerJsonAsync(await admin.PostAsync($"/api/reembolsos/{id}/aprovar", null, Ct), HttpStatusCode.OK);

        var edicao = await colaborador.PutAsJsonAsync($"/api/reembolsos/{id}", new
        {
            tipoDespesaId = tipoId,
            titulo = "Novo título",
            descricao = "Nova descrição",
            valor = 10m,
            dataDespesa = "2026-03-09",
        }, Json, Ct);
        var cancelamento = await colaborador.DeleteAsync($"/api/reembolsos/{id}", Ct);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, edicao.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelamento.StatusCode);
    }

    [Fact]
    public async Task Colaborador_cancela_reembolso_pendente()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, colaborador) = await CriarColaboradorComAcessoAsync(admin);
        var id = await CriarAsync(colaborador, "/api/reembolsos", NovoReembolso(tipoId));

        Assert.Equal(HttpStatusCode.NoContent, (await colaborador.DeleteAsync($"/api/reembolsos/{id}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await colaborador.GetAsync($"/api/reembolsos/{id}", Ct)).StatusCode);
    }

    [Fact]
    public async Task Somente_administrador_marca_como_pago()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, colaborador) = await CriarColaboradorComAcessoAsync(admin);
        var (_, _, analista) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");
        var id = await CriarAsync(colaborador, "/api/reembolsos", NovoReembolso(tipoId));
        await LerJsonAsync(await analista.PostAsync($"/api/reembolsos/{id}/aprovar", null, Ct), HttpStatusCode.OK);

        Assert.Equal(HttpStatusCode.Forbidden, (await analista.PostAsync($"/api/reembolsos/{id}/pagar", null, Ct)).StatusCode);

        var pago = await LerJsonAsync(await admin.PostAsync($"/api/reembolsos/{id}/pagar", null, Ct), HttpStatusCode.OK);
        Assert.Equal("Pago", pago.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Listagem_nao_traz_o_arquivo_e_comprovante_e_baixado_separadamente()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, colaborador) = await CriarColaboradorComAcessoAsync(admin);
        var id = await CriarAsync(colaborador, "/api/reembolsos", NovoReembolso(tipoId));

        var lista = await colaborador.GetStringAsync("/api/reembolsos", Ct);
        Assert.DoesNotContain(Convert.ToBase64String(PdfFalso), lista, StringComparison.Ordinal);

        var arquivo = await colaborador.GetAsync($"/api/reembolsos/{id}/comprovante", Ct);
        Assert.Equal(HttpStatusCode.OK, arquivo.StatusCode);
        Assert.Equal("application/pdf", arquivo.Content.Headers.ContentType?.MediaType);
        Assert.Equal(PdfFalso, await arquivo.Content.ReadAsByteArrayAsync(Ct));
    }

    [Fact]
    public async Task Comprovante_com_tipo_nao_permitido_ou_grande_demais_retorna_400()
    {
        var admin = await ClienteAdminAsync();
        var tipoId = await CriarTipoDespesaAsync(admin);
        var (_, colaborador) = await CriarColaboradorComAcessoAsync(admin);

        var executavel = await colaborador.PostAsJsonAsync("/api/reembolsos",
            NovoReembolso(tipoId, contentType: "application/x-msdownload"), Json, Ct);
        var grandeDemais = await colaborador.PostAsJsonAsync("/api/reembolsos",
            NovoReembolso(tipoId, conteudo: new byte[(5 * 1024 * 1024) + 1]), Json, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, executavel.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, grandeDemais.StatusCode);
    }
}
