using RabbitMQ.Client;

namespace FactoryControll.Infrastructure.Mensageria.Interfaces;

internal interface IConexaoRabbitMq
{
    Task<IConnection> ObterAsync(CancellationToken cancellationToken);
}
