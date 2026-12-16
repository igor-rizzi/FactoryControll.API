using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FactoryControll.IntegrationTests.Infraestrutura;

/// <summary>Atalhos para os cenários de teste: autenticação e criação de dados via API (nunca direto no banco).</summary>
public abstract class ApiTestBase(FactoryControllApiFactory api)
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    protected FactoryControllApiFactory Api { get; } = api;

    protected static CancellationToken Ct => TestContext.Current.CancellationToken;

    protected static string Unico(string prefixo) => $"{prefixo} {Guid.NewGuid():N}"[..Math.Min(prefixo.Length + 33, 100)];

    protected static string EmailUnico(string prefixo = "pessoa") => $"{prefixo}.{Guid.NewGuid():N}@teste.local";

    protected HttpClient ClienteAnonimo() => Api.CreateClient();

    protected async Task<HttpClient> ClienteAutenticadoAsync(string email, string senha)
    {
        var token = await ObterTokenAsync(email, senha);
        var cliente = Api.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }

    protected Task<HttpClient> ClienteAdminAsync() =>
        ClienteAutenticadoAsync(FactoryControllApiFactory.EmailAdmin, FactoryControllApiFactory.SenhaAdmin);

    protected async Task<string> ObterTokenAsync(string email, string senha)
    {
        var resposta = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/login", new { email, senha }, Json, Ct);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>(Json, Ct);
        return corpo.GetProperty("token").GetString()!;
    }

    /// <summary>Usa o link enviado por e-mail (convite ou recuperação) para definir a senha, como faria o usuário.</summary>
    protected async Task DefinirSenhaPeloEmailAsync(string email, string novaSenha)
    {
        var token = Api.Emails.TokenDoUltimoEmailPara(email);
        var resposta = await ClienteAnonimo().PostAsJsonAsync("/api/autenticacao/redefinir-senha",
            new { email, token, novaSenha, confirmacaoNovaSenha = novaSenha }, Json, Ct);
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
    }

    protected static async Task<JsonElement> LerJsonAsync(HttpResponseMessage resposta, HttpStatusCode esperado)
    {
        var corpo = await resposta.Content.ReadAsStringAsync(Ct);
        Assert.True(resposta.StatusCode == esperado, $"Esperado {(int)esperado}, recebido {(int)resposta.StatusCode}: {corpo}");
        return string.IsNullOrEmpty(corpo) ? default : JsonDocument.Parse(corpo).RootElement.Clone();
    }

    protected static async Task<long> CriarAsync(HttpClient cliente, string rota, object corpo)
    {
        var resposta = await cliente.PostAsJsonAsync(rota, corpo, Json, Ct);
        var json = await LerJsonAsync(resposta, HttpStatusCode.Created);
        return json.GetProperty("id").GetInt64();
    }

    protected async Task<(long CargoId, long FuncaoId)> CriarCargoEFuncaoAsync(HttpClient admin)
    {
        var cargoId = await CriarAsync(admin, "/api/cargos", new { nome = Unico("Cargo"), descricao = "Cargo de teste" });
        var funcaoId = await CriarAsync(admin, "/api/funcoes", new { nome = Unico("Função"), descricao = "Função de teste" });
        return (cargoId, funcaoId);
    }

    protected static object NovoColaborador(long cargoId, long funcaoId, string email, string? cpf = null) => new
    {
        cpf = cpf ?? CpfAleatorio(),
        nome = "Colaborador de Teste",
        email,
        dataNascimento = "1990-05-10",
        dataAdmissao = "2020-01-15",
        cargoId,
        funcaoId,
    };

    /// <summary>Cria um colaborador via API e define a senha pelo convite. Retorna o Id e um cliente autenticado.</summary>
    protected async Task<(long ColaboradorId, HttpClient Cliente)> CriarColaboradorComAcessoAsync(HttpClient admin)
    {
        var (cargoId, funcaoId) = await CriarCargoEFuncaoAsync(admin);
        var email = EmailUnico("colaborador");
        var id = await CriarAsync(admin, "/api/colaboradores", NovoColaborador(cargoId, funcaoId, email));

        const string senha = "Colab@Teste123";
        await DefinirSenhaPeloEmailAsync(email, senha);
        return (id, await ClienteAutenticadoAsync(email, senha));
    }

    /// <summary>Cria um usuário do tipo informado via API e define a senha pelo convite.</summary>
    protected async Task<(long UsuarioId, string Email, HttpClient Cliente)> CriarUsuarioComAcessoAsync(HttpClient admin, string tipoUsuario)
    {
        var email = EmailUnico(tipoUsuario.ToLowerInvariant());
        var id = await CriarAsync(admin, "/api/usuarios", new { nome = "Usuário de Teste", email, tipoUsuario });

        const string senha = "Usuario@Teste123";
        await DefinirSenhaPeloEmailAsync(email, senha);
        return (id, email, await ClienteAutenticadoAsync(email, senha));
    }

    /// <summary>Gera um CPF válido (com dígitos verificadores corretos) para evitar colisão de índice único.</summary>
    protected static string CpfAleatorio()
    {
        var digitos = Enumerable.Range(0, 9).Select(_ => Random.Shared.Next(0, 10)).ToList();
        if (digitos.Distinct().Count() == 1)
            digitos[0] = (digitos[0] + 1) % 10;

        for (var tamanho = 9; tamanho <= 10; tamanho++)
        {
            var soma = 0;
            for (var i = 0; i < tamanho; i++)
                soma += digitos[i] * (tamanho + 1 - i);
            var resto = soma % 11;
            digitos.Add(resto < 2 ? 0 : 11 - resto);
        }

        return string.Concat(digitos);
    }
}
