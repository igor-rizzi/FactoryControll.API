using FactoryControll.Contracts.Emails;

namespace FactoryControll.EmailWorker.Envio;

internal interface IEnviadorEmail
{
    Task EnviarAsync(EmailSolicitado email, CancellationToken cancellationToken);
}
