using System.Text.Json;
using RabbitMQ.Client;

namespace FactoryControll.Contracts.Mensageria;

/// <summary>
/// Fonte única dos nomes e da topologia da fila de e-mails. Publicador e consumidor declaram a MESMA topologia
/// (operação idempotente), então qualquer um pode subir primeiro.
/// Mensagens rejeitadas pelo consumidor vão para a fila de mensagens mortas (<see cref="FilaMortas"/>) para análise.
/// </summary>
public static class TopologiaEmails
{
    public const string Fila = "emails.enviar";
    public const string ExchangeMortas = "emails.dlx";
    public const string FilaMortas = "emails.enviar.dlq";

    public static JsonSerializerOptions Serializacao { get; } = new(JsonSerializerDefaults.Web);

    public static async Task DeclararAsync(IChannel canal, CancellationToken cancellationToken)
    {
        await canal.ExchangeDeclareAsync(ExchangeMortas, ExchangeType.Direct, durable: true, autoDelete: false, cancellationToken: cancellationToken);
        await canal.QueueDeclareAsync(FilaMortas, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        await canal.QueueBindAsync(FilaMortas, ExchangeMortas, routingKey: Fila, cancellationToken: cancellationToken);

        var argumentos = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = ExchangeMortas,
            ["x-dead-letter-routing-key"] = Fila,
        };
        await canal.QueueDeclareAsync(Fila, durable: true, exclusive: false, autoDelete: false, arguments: argumentos, cancellationToken: cancellationToken);
    }
}
