using System.Net;
using System.Net.Http.Json;
using FactoryControll.IntegrationTests.Infraestrutura;

namespace FactoryControll.IntegrationTests.Cenarios;

[Collection(ApiCollection.Nome)]
public class AutenticacaoTests(FactoryControllApiFactory api) : ApiTestBase(api)
{
    [Fact]
    public async Task Token_emitido_no_login_da_acesso_a_endpoint_protegido()
    {
        var admin = await ClienteAdminAsync();

        var resposta = await admin.GetAsync("/api/cargos", Ct);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task Login_com_senha_errada_retorna_401_em_problem_details()
    {
        var resposta = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login",
            new { email = FactoryControllApiFactory.EmailAdmin, senha = "senha-errada" }, Json, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Endpoint_protegido_sem_token_retorna_401()
    {
        var resposta = await ClienteAnonimo().GetAsync("/api/cargos", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Recuperacao_de_senha_para_email_inexistente_responde_igual_e_nao_envia_email()
    {
        var email = EmailUnico("inexistente");

        var resposta = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/recuperar-senha", new { email }, Json, Ct);

        Assert.Equal(HttpStatusCode.Accepted, resposta.StatusCode);
        Assert.Empty(Api.Emails.EnviadosPara(email));
    }

    [Fact]
    public async Task Fluxo_completo_de_recuperacao_de_senha_troca_a_senha()
    {
        var admin = await ClienteAdminAsync();
        var (_, email, _) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");

        var solicitacao = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/recuperar-senha", new { email }, Json, Ct);
        Assert.Equal(HttpStatusCode.Accepted, solicitacao.StatusCode);
        Assert.Contains(FactoryControllApiFactory.UrlDefinicaoSenha, Api.Emails.UltimoPara(email).CorpoHtml);

        await DefinirSenhaPeloEmailAsync(email, "NovaSenha@456");

        Assert.NotEmpty(await ObterTokenAsync(email, "NovaSenha@456"));
        var loginAntigo = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login",
            new { email, senha = "Usuario@Teste123" }, Json, Ct);
        Assert.Equal(HttpStatusCode.Unauthorized, loginAntigo.StatusCode);
    }

    [Fact]
    public async Task Redefinir_senha_com_token_invalido_retorna_400()
    {
        var resposta = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/redefinir-senha", new
        {
            email = FactoryControllApiFactory.EmailAdmin,
            token = "token-invalido",
            novaSenha = "Qualquer@123",
            confirmacaoNovaSenha = "Qualquer@123",
        }, Json, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Conta_e_bloqueada_apos_cinco_senhas_erradas()
    {
        var admin = await ClienteAdminAsync();
        var (_, email, _) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");

        for (var tentativa = 0; tentativa < 5; tentativa++)
            await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login", new { email, senha = "errada" }, Json, Ct);

        var comSenhaCorreta = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login",
            new { email, senha = "Usuario@Teste123" }, Json, Ct);
        Assert.Equal(HttpStatusCode.Unauthorized, comSenhaCorreta.StatusCode);
    }
}
