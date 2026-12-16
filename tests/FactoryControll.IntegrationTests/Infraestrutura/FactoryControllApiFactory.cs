using FactoryControll.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FactoryControll.IntegrationTests.Infraestrutura;

/// <summary>
/// Sobe a API real em memória contra um PostgreSQL real. Somente a fila de e-mails (fronteira externa) é substituída.
/// </summary>
public sealed class FactoryControllApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string EmailAdmin = "admin@teste.local";
    public const string SenhaAdmin = "Admin@Teste123";
    public const string UrlDefinicaoSenha = "https://app.teste/definir-senha";

    private readonly BancoDeDadosDeTeste _banco = new();

    public FilaEmailFake Emails { get; } = new();

    public async ValueTask InitializeAsync()
    {
        await _banco.IniciarAsync();

        // Força a inicialização do host (migrations + seed) antes do primeiro teste.
        _ = Server;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:FactoryControllDbContext", _banco.ConnectionString);
        builder.UseSetting("Database:AplicarMigrationsNaInicializacao", "true");
        builder.UseSetting("Jwt:Chave", "chave-exclusiva-dos-testes-de-integracao-32+");
        builder.UseSetting("Jwt:Emissor", "FactoryControll.API");
        builder.UseSetting("Jwt:Audiencia", "FactoryControll.Testes");
        builder.UseSetting("FrontEnd:UrlDefinicaoSenha", UrlDefinicaoSenha);
        builder.UseSetting("SeedAdmin:Email", EmailAdmin);
        builder.UseSetting("SeedAdmin:Senha", SenhaAdmin);
        builder.UseSetting("RateLimiting:Autenticacao:RequisicoesPorMinuto", "10000");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IFilaEmail>();
            services.AddSingleton<IFilaEmail>(Emails);
        });
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _banco.DisposeAsync();
    }
}

[CollectionDefinition(Nome)]
public sealed class ApiCollection : ICollectionFixture<FactoryControllApiFactory>
{
    public const string Nome = "API";
}
