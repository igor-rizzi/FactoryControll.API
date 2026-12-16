using System.Text.Json;
using FactoryControll.Contracts.Emails;
using FactoryControll.Contracts.Mensageria;
using FactoryControll.EmailWorker.Envio.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FactoryControll.EmailWorker.Consumo.Services;

/// <summary>
/// Consome <see cref="TopologiaEmails.Fila"/> com confirmação manual (ack só depois do envio).
/// Falhas transitórias são tentadas novamente; mensagens que continuam falhando (ou inválidas) vão para a DLQ
/// (<see cref="TopologiaEmails.FilaMortas"/>) em vez de voltar para a fila em loop.
/// </summary>
internal sealed partial class ConsumidorFilaEmails(
    IOptions<RabbitMqOptions> rabbitMq,
    IEnviadorEmail enviador,
    ILogger<ConsumidorFilaEmails> logger) : BackgroundService
{
    private const ushort MensagensPorVez = 5;
    private const int TentativasDeEnvio = 3;
    private static readonly TimeSpan EsperaParaReconectar = TimeSpan.FromSeconds(10);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumirAteEncerrarAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Broker indisponível na subida: tenta de novo (depois de conectado, a recuperação é automática).
                LogFalhaDeConexao(logger, ex, EsperaParaReconectar.TotalSeconds);
                await Task.Delay(EsperaParaReconectar, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }
    }

    private async Task ConsumirAteEncerrarAsync(CancellationToken stoppingToken)
    {
        var fabrica = rabbitMq.Value.CriarConnectionFactory("FactoryControll.EmailWorker");
        await using var conexao = await fabrica.CreateConnectionAsync(stoppingToken);
        await using var canal = await conexao.CreateChannelAsync(cancellationToken: stoppingToken);

        await TopologiaEmails.DeclararAsync(canal, stoppingToken);
        await canal.BasicQosAsync(prefetchSize: 0, prefetchCount: MensagensPorVez, global: false, stoppingToken);

        var consumidor = new AsyncEventingBasicConsumer(canal);
        consumidor.ReceivedAsync += (_, entrega) => ProcessarAsync(canal, entrega, stoppingToken);
        await canal.BasicConsumeAsync(TopologiaEmails.Fila, autoAck: false, consumidor, stoppingToken);

        LogConsumindo(logger, TopologiaEmails.Fila);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessarAsync(IChannel canal, BasicDeliverEventArgs entrega, CancellationToken stoppingToken)
    {
        var idMensagem = entrega.BasicProperties.MessageId ?? "(sem id)";

        EmailSolicitado? email;
        try
        {
            email = JsonSerializer.Deserialize<EmailSolicitado>(entrega.Body.Span, TopologiaEmails.Serializacao);
        }
        catch (JsonException ex)
        {
            LogMensagemInvalida(logger, ex, idMensagem);
            email = null;
        }

        if (email is null)
        {
            await canal.BasicNackAsync(entrega.DeliveryTag, multiple: false, requeue: false, CancellationToken.None);
            return;
        }

        for (var tentativa = 1; ; tentativa++)
        {
            try
            {
                await enviador.EnviarAsync(email, stoppingToken);
                await canal.BasicAckAsync(entrega.DeliveryTag, multiple: false, CancellationToken.None);
                LogEnviado(logger, idMensagem);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return; // sem ack: o broker devolve a mensagem para a fila quando o canal fechar
            }
            catch (Exception ex) when (tentativa < TentativasDeEnvio)
            {
                LogNovaTentativa(logger, ex, idMensagem, tentativa);
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, tentativa)), stoppingToken);
            }
            catch (Exception ex)
            {
                LogEnvioFalhou(logger, ex, idMensagem, TentativasDeEnvio);
                await canal.BasicNackAsync(entrega.DeliveryTag, multiple: false, requeue: false, CancellationToken.None);
                return;
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Consumindo a fila {Fila}.")]
    private static partial void LogConsumindo(ILogger logger, string fila);

    [LoggerMessage(Level = LogLevel.Information, Message = "E-mail {IdMensagem} enviado.")]
    private static partial void LogEnviado(ILogger logger, string idMensagem);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Falha ao conectar ao RabbitMQ. Nova tentativa em {Segundos}s.")]
    private static partial void LogFalhaDeConexao(ILogger logger, Exception ex, double segundos);

    [LoggerMessage(Level = LogLevel.Error, Message = "Mensagem {IdMensagem} inválida; enviada para a fila de mensagens mortas.")]
    private static partial void LogMensagemInvalida(ILogger logger, Exception ex, string idMensagem);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Falha ao enviar o e-mail {IdMensagem} (tentativa {Tentativa}).")]
    private static partial void LogNovaTentativa(ILogger logger, Exception ex, string idMensagem, int tentativa);

    [LoggerMessage(Level = LogLevel.Error, Message = "E-mail {IdMensagem} não enviado após {Tentativas} tentativas; enviado para a fila de mensagens mortas.")]
    private static partial void LogEnvioFalhou(ILogger logger, Exception ex, string idMensagem, int tentativas);
}
