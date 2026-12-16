using System.Text.Json;
using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Common.Models;
using FactoryControll.Contracts.Emails;
using FactoryControll.Contracts.Mensageria;
using FactoryControll.InfraFramework.DependencyInjection;
using FactoryControll.Infrastructure.Mensageria.Interfaces;
using RabbitMQ.Client;

namespace FactoryControll.Infrastructure.Mensageria.Services;

/// <summary>
/// Publica e-mails para o EmailWorker. Mensagens persistentes + confirmação do broker (publisher confirms):
/// quando o método retorna, o RabbitMQ já gravou a mensagem.
/// </summary>
internal sealed class FilaEmailRabbitMq(IConexaoRabbitMq conexao) : IFilaEmail, ISingletonDependency
{
    private static readonly CreateChannelOptions OpcoesCanal = new(
        publisherConfirmationsEnabled: true,
        publisherConfirmationTrackingEnabled: true);

    public async Task EnfileirarAsync(MensagemEmail mensagem, CancellationToken cancellationToken)
    {
        var conexaoAberta = await conexao.ObterAsync(cancellationToken);
        await using var canal = await conexaoAberta.CreateChannelAsync(OpcoesCanal, cancellationToken);

        await TopologiaEmails.DeclararAsync(canal, cancellationToken);

        var corpo = JsonSerializer.SerializeToUtf8Bytes(
            new EmailSolicitado(mensagem.Para, mensagem.Assunto, mensagem.CorpoHtml),
            TopologiaEmails.Serializacao);

        var propriedades = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString(),
        };

        await canal.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: TopologiaEmails.Fila,
            mandatory: true,
            basicProperties: propriedades,
            body: corpo,
            cancellationToken: cancellationToken);
    }
}
