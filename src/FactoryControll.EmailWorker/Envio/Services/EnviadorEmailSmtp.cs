using FactoryControll.Contracts.Emails;
using FactoryControll.EmailWorker.Envio.Interfaces;
using FactoryControll.EmailWorker.Envio.Models;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace FactoryControll.EmailWorker.Envio.Services;

internal sealed class EnviadorEmailSmtp(IOptions<SmtpOptions> opcoes) : IEnviadorEmail
{
    public async Task EnviarAsync(EmailSolicitado email, CancellationToken cancellationToken)
    {
        var smtp = opcoes.Value;

        using var mensagem = new MimeMessage();
        mensagem.From.Add(new MailboxAddress(smtp.NomeRemetente, smtp.EmailRemetente));
        mensagem.To.Add(MailboxAddress.Parse(email.Para));
        mensagem.Subject = email.Assunto;
        mensagem.Body = new BodyBuilder { HtmlBody = email.CorpoHtml }.ToMessageBody();

        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(smtp.Host, smtp.Porta, smtp.Seguranca, cancellationToken);

        if (!string.IsNullOrEmpty(smtp.Usuario))
            await cliente.AuthenticateAsync(smtp.Usuario, smtp.Senha ?? string.Empty, cancellationToken);

        await cliente.SendAsync(mensagem, cancellationToken);
        await cliente.DisconnectAsync(quit: true, cancellationToken);
    }
}
