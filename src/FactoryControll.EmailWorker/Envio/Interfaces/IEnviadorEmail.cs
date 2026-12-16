using FactoryControll.Contracts.Emails;

namespace FactoryControll.EmailWorker.Envio.Interfaces;

internal interface IEnviadorEmail
{
    Task EnviarAsync(EmailSolicitado email, CancellationToken cancellationToken);
}
