using System.ComponentModel.DataAnnotations;
using MailKit.Security;

namespace FactoryControll.EmailWorker.Envio.Models;

/// <summary>Servidor SMTP (seção "Smtp"). Usuário/senha vêm de user-secrets ou variáveis de ambiente.</summary>
internal sealed class SmtpOptions
{
    public const string Secao = "Smtp";

    [Required]
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int Porta { get; init; } = 587;

    /// <summary>Auto (padrão) negocia TLS; use None apenas para servidores locais como o Mailpit.</summary>
    public SecureSocketOptions Seguranca { get; init; } = SecureSocketOptions.Auto;

    /// <summary>Opcional: sem usuário, não autentica (útil para o Mailpit).</summary>
    public string? Usuario { get; init; }

    public string? Senha { get; init; }

    [Required, EmailAddress]
    public string EmailRemetente { get; init; } = string.Empty;

    public string NomeRemetente { get; init; } = "FactoryControll";
}
