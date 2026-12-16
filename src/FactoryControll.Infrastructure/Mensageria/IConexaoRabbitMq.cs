using RabbitMQ.Client;

namespace FactoryControll.Infrastructure.Mensageria;

internal interface IConexaoRabbitMq
{
    Task<IConnection> ObterAsync(CancellationToken cancellationToken);
}
