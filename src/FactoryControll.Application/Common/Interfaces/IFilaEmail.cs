using FactoryControll.Application.Common.Models;

namespace FactoryControll.Application.Common.Interfaces;

/// <summary>Envio assíncrono de e-mails: a mensagem vai para uma fila e é entregue pelo EmailWorker.</summary>
public interface IFilaEmail
{
    Task EnfileirarAsync(MensagemEmail mensagem, CancellationToken cancellationToken);
}
