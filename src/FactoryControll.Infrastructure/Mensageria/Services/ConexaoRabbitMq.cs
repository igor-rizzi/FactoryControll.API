using FactoryControll.Contracts.Mensageria;
using FactoryControll.InfraFramework.DependencyInjection;
using FactoryControll.Infrastructure.Mensageria.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FactoryControll.Infrastructure.Mensageria.Services;

/// <summary>
/// Conexão ÚNICA com o RabbitMQ por processo (conexões são caras; canais são baratos).
/// Aberta sob demanda, para a API subir mesmo com o broker fora do ar.
/// </summary>
internal sealed class ConexaoRabbitMq(IOptions<RabbitMqOptions> opcoes) : IConexaoRabbitMq, ISingletonDependency, IAsyncDisposable
{
    private readonly SemaphoreSlim _trava = new(1, 1);
    private IConnection? _conexao;

    public async Task<IConnection> ObterAsync(CancellationToken cancellationToken)
    {
        if (_conexao is { IsOpen: true })
            return _conexao;

        await _trava.WaitAsync(cancellationToken);
        try
        {
            if (_conexao is { IsOpen: true })
                return _conexao;

            if (_conexao is not null)
                await _conexao.DisposeAsync();

            _conexao = await opcoes.Value.CriarConnectionFactory("FactoryControll.API").CreateConnectionAsync(cancellationToken);
            return _conexao;
        }
        finally
        {
            _trava.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_conexao is not null)
            await _conexao.DisposeAsync();

        _trava.Dispose();
    }
}
