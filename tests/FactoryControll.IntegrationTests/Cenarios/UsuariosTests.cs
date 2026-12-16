using System.Net;
using System.Net.Http.Json;
using FactoryControll.IntegrationTests.Infraestrutura;

namespace FactoryControll.IntegrationTests.Cenarios;

[Collection(ApiCollection.Nome)]
public class UsuariosTests(FactoryControllApiFactory api) : ApiTestBase(api)
{
    [Fact]
    public async Task Usuario_nunca_e_devolvido_com_senha()
    {
        var admin = await ClienteAdminAsync();
        var email = EmailUnico("semsenha");

        var criacao = await admin.PostAsJsonAsync("/api/usuarios",
            new { nome = "Ana", email, tipoUsuario = "AnalistaFinanceiro", senha = "Tentativa@123" }, Json, Ct);
        var criado = await LerJsonAsync(criacao, HttpStatusCode.Created);
        var listagem = await LerJsonAsync(await admin.GetAsync("/api/usuarios?tamanhoPagina=100", Ct), HttpStatusCode.OK);

        Assert.False(criado.TryGetProperty("senha", out _));
        Assert.All(listagem.GetProperty("itens").EnumerateArray(), item => Assert.False(item.TryGetProperty("senha", out _)));
        Assert.DoesNotContain("Tentativa@123", listagem.GetRawText(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Senha_enviada_na_criacao_e_ignorada_e_o_acesso_vem_pelo_convite()
    {
        var admin = await ClienteAdminAsync();
        var email = EmailUnico("convite");
        await CriarAsync(admin, "/api/usuarios", new { nome = "Ana", email, tipoUsuario = "AnalistaFinanceiro", senha = "Tentativa@123" });

        var loginComSenhaEnviada = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login",
            new { email, senha = "Tentativa@123" }, Json, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, loginComSenhaEnviada.StatusCode);
        Assert.Single(Api.Emails.EnviadosPara(email));
    }

    [Fact]
    public async Task Alterar_tipo_do_usuario_altera_as_permissoes_no_proximo_login()
    {
        var admin = await ClienteAdminAsync();
        var (id, email, analista) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");
        Assert.Equal(HttpStatusCode.Forbidden, (await analista.GetAsync("/api/cargos", Ct)).StatusCode);

        var atualizacao = await admin.PutAsJsonAsync($"/api/usuarios/{id}",
            new { nome = "Promovido", email, tipoUsuario = "Administrador" }, Json, Ct);
        await LerJsonAsync(atualizacao, HttpStatusCode.OK);

        var promovido = await ClienteAutenticadoAsync(email, "Usuario@Teste123");
        Assert.Equal(HttpStatusCode.OK, (await promovido.GetAsync("/api/cargos", Ct)).StatusCode);
    }

    [Fact]
    public async Task Remover_usuario_remove_o_acesso()
    {
        var admin = await ClienteAdminAsync();
        var (id, email, _) = await CriarUsuarioComAcessoAsync(admin, "AnalistaFinanceiro");

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/usuarios/{id}", Ct)).StatusCode);

        var login = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login",
            new { email, senha = "Usuario@Teste123" }, Json, Ct);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }
}
