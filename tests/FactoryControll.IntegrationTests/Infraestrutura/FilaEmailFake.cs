using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Common.Models;

namespace FactoryControll.IntegrationTests.Infraestrutura;

/// <summary>Substitui o RabbitMQ (fronteira externa) e guarda os e-mails enfileirados para inspeção.</summary>
public sealed partial class FilaEmailFake : IFilaEmail
{
    private readonly ConcurrentQueue<MensagemEmail> _mensagens = new();

    public Task EnfileirarAsync(MensagemEmail mensagem, CancellationToken cancellationToken)
    {
        _mensagens.Enqueue(mensagem);
        return Task.CompletedTask;
    }

    public IReadOnlyList<MensagemEmail> EnviadosPara(string email) =>
        _mensagens.Where(m => string.Equals(m.Para, email, StringComparison.OrdinalIgnoreCase)).ToList();

    public MensagemEmail UltimoPara(string email) =>
        EnviadosPara(email).LastOrDefault()
        ?? throw new InvalidOperationException($"Nenhum e-mail foi enfileirado para {email}.");

    /// <summary>Extrai o token do link de definição de senha contido no corpo do e-mail.</summary>
    public string TokenDoUltimoEmailPara(string email)
    {
        // O link está dentro de um atributo HTML (com "&amp;"): decodifica como o navegador faria.
        var corpo = System.Net.WebUtility.HtmlDecode(UltimoPara(email).CorpoHtml);
        var resultado = RegexToken().Match(corpo);

        return resultado.Success
            ? Uri.UnescapeDataString(resultado.Groups["token"].Value)
            : throw new InvalidOperationException("O e-mail não contém link com token.");
    }

    [GeneratedRegex("[?&]token=(?<token>[^\"&]+)")]
    private static partial Regex RegexToken();
}
