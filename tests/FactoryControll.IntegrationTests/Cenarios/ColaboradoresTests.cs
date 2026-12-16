using System.Net;
using System.Net.Http.Json;
using FactoryControll.IntegrationTests.Infraestrutura;

namespace FactoryControll.IntegrationTests.Cenarios;

[Collection(ApiCollection.Nome)]
public class ColaboradoresTests(FactoryControllApiFactory api) : ApiTestBase(api)
{
    [Fact]
    public async Task Criar_colaborador_envia_convite_e_o_convite_da_acesso_ao_sistema()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);
        var email = EmailUnico("convite");

        var resposta = await admin.PostAsJsonAsync("/api/colaboradores", NovoColaborador(cargoId, funcaoId, email), Json, Ct);
        var criado = await LerJsonAsync(resposta, HttpStatusCode.Created);

        Assert.Equal("1990-05-10", criado.GetProperty("dataNascimento").GetString());
        Assert.True(criado.GetProperty("ativo").GetBoolean());
        Assert.Single(Api.Emails.EnviadosPara(email));

        await DefinirSenhaPeloEmailAsync(email, "Primeira@Senha1");
        Assert.NotEmpty(await ObterTokenAsync(email, "Primeira@Senha1"));
    }

    [Fact]
    public async Task Convite_nao_contem_senha_em_texto()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);
        var email = EmailUnico("semsenha");

        await CriarAsync(admin, "/api/colaboradores", NovoColaborador(cargoId, funcaoId, email));

        var corpo = Api.Emails.UltimoPara(email).CorpoHtml;
        Assert.DoesNotContain("Senha:", corpo, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(FactoryControllApiFactory.UrlDefinicaoSenha, corpo);
    }

    [Fact]
    public async Task Cargo_inexistente_retorna_400_indicando_o_campo()
    {
        var admin = await ClienteAdminAsync();
        var (_, funcaoId) = await CriarCargoEFuncaoAsync(admin);

        var resposta = await admin.PostAsJsonAsync("/api/colaboradores",
            NovoColaborador(cargoId: 999_999, funcaoId, EmailUnico()), Json, Ct);

        var problema = await LerJsonAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(problema.GetProperty("errors").TryGetProperty("cargoId", out _));
    }

    [Fact]
    public async Task Cpf_com_digito_verificador_invalido_retorna_400()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);

        var resposta = await admin.PostAsJsonAsync("/api/colaboradores",
            NovoColaborador(cargoId, funcaoId, EmailUnico(), cpf: "12345678900"), Json, Ct);

        var problema = await LerJsonAsync(resposta, HttpStatusCode.BadRequest);
        Assert.True(problema.GetProperty("errors").TryGetProperty("cpf", out _));
    }

    [Fact]
    public async Task Email_ja_utilizado_retorna_409_sem_criar_registros_parciais()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);
        var email = EmailUnico("duplicado");
        await CriarAsync(admin, "/api/colaboradores", NovoColaborador(cargoId, funcaoId, email));
        var totalAntes = (await LerJsonAsync(await admin.GetAsync("/api/colaboradores", Ct), HttpStatusCode.OK)).GetProperty("total").GetInt32();

        var resposta = await admin.PostAsJsonAsync("/api/colaboradores", NovoColaborador(cargoId, funcaoId, email), Json, Ct);

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        var totalDepois = (await LerJsonAsync(await admin.GetAsync("/api/colaboradores", Ct), HttpStatusCode.OK)).GetProperty("total").GetInt32();
        Assert.Equal(totalAntes, totalDepois);
    }

    [Fact]
    public async Task Alterar_email_do_colaborador_altera_o_login()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);
        var emailAntigo = EmailUnico("antigo");
        var id = await CriarAsync(admin, "/api/colaboradores", NovoColaborador(cargoId, funcaoId, emailAntigo));
        await DefinirSenhaPeloEmailAsync(emailAntigo, "Senha@Inicial1");
        var colaborador = await LerJsonAsync(await admin.GetAsync($"/api/colaboradores/{id}", Ct), HttpStatusCode.OK);

        var emailNovo = EmailUnico("novo");
        var atualizacao = await admin.PutAsJsonAsync($"/api/colaboradores/{id}", new
        {
            cpf = colaborador.GetProperty("cpf").GetString(),
            nome = "Colaborador Renomeado",
            email = emailNovo,
            dataNascimento = "1990-05-10",
            dataAdmissao = "2020-01-15",
            cargoId,
            funcaoId,
        }, Json, Ct);
        await LerJsonAsync(atualizacao, HttpStatusCode.OK);

        Assert.NotEmpty(await ObterTokenAsync(emailNovo, "Senha@Inicial1"));
    }

    [Fact]
    public async Task Colaborador_com_rescisao_passada_aparece_inativo()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);

        var resposta = await admin.PostAsJsonAsync("/api/colaboradores", new
        {
            cpf = CpfAleatorio(),
            nome = "Ex Colaborador",
            email = EmailUnico("ex"),
            dataNascimento = "1985-01-01",
            dataAdmissao = "2010-01-01",
            dataRescisao = "2015-01-01",
            cargoId,
            funcaoId,
        }, Json, Ct);

        var criado = await LerJsonAsync(resposta, HttpStatusCode.Created);
        Assert.False(criado.GetProperty("ativo").GetBoolean());
    }

    [Fact]
    public async Task Remover_colaborador_remove_tambem_o_acesso_dele()
    {
        var admin = await ClienteAdminAsync();
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);
        var email = EmailUnico("removido");
        var id = await CriarAsync(admin, "/api/colaboradores", NovoColaborador(cargoId, funcaoId, email));
        await DefinirSenhaPeloEmailAsync(email, "Colab@Teste123");

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/colaboradores/{id}", Ct)).StatusCode);

        var login = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login", new { email, senha = "Colab@Teste123" }, Json, Ct);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/colaboradores/{id}", Ct)).StatusCode);
    }

    [Fact]
    public async Task Remover_colaborador_com_reembolsos_retorna_409_e_mantem_o_cadastro()
    {
        var admin = await ClienteAdminAsync();
        var (colaboradorId, cliente) = await CriarColaboradorComAcessoAsync(admin);
        var tipoId = await CriarAsync(admin, "/api/tipos-despesa", new { descricao = Unico("Hospedagem") });
        await CriarAsync(cliente, "/api/reembolsos", new
        {
            tipoDespesaId = tipoId,
            titulo = "Hotel",
            descricao = "Diária",
            valor = 300m,
            dataDespesa = "2026-03-10",
            comprovanteNomeArquivo = "nota.pdf",
            comprovanteContentType = "application/pdf",
            comprovanteConteudo = Convert.ToBase64String("%PDF-1.4"u8.ToArray()),
        });

        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/colaboradores/{colaboradorId}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/reembolsos", Ct)).StatusCode);
    }
}
