using Npgsql;
using Testcontainers.PostgreSql;

namespace FactoryControll.IntegrationTests.Infraestrutura;

/// <summary>
/// Cria um banco PostgreSQL exclusivo para a execução dos testes.
/// Se a variável FACTORYCONTROLL_TESTES_POSTGRES estiver definida (ex.: no CI), usa esse servidor;
/// caso contrário sobe um container com Testcontainers (requer Docker).
/// </summary>
public sealed class BancoDeDadosDeTeste : IAsyncDisposable
{
    public const string VariavelDeAmbiente = "FACTORYCONTROLL_TESTES_POSTGRES";

    private PostgreSqlContainer? _container;

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task IniciarAsync()
    {
        var servidor = Environment.GetEnvironmentVariable(VariavelDeAmbiente);

        if (string.IsNullOrWhiteSpace(servidor))
        {
            _container = new PostgreSqlBuilder("postgres:16-alpine").Build();
            await _container.StartAsync();
            servidor = _container.GetConnectionString();
        }

        ConnectionString = new NpgsqlConnectionStringBuilder(servidor)
        {
            Database = $"factorycontroll_testes_{Guid.NewGuid():N}",
        }.ConnectionString;
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
            return;
        }

        if (string.IsNullOrEmpty(ConnectionString))
            return;

        NpgsqlConnection.ClearAllPools();
        var builder = new NpgsqlConnectionStringBuilder(ConnectionString);
        var nomeBanco = builder.Database;
        builder.Database = "postgres";

        await using var conexao = new NpgsqlConnection(builder.ConnectionString);
        await conexao.OpenAsync();
        await using var comando = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{nomeBanco}\" WITH (FORCE)", conexao);
        await comando.ExecuteNonQueryAsync();
    }
}
