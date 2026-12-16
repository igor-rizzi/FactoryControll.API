using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Common.Services;
using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FactoryControll.Application.Identidade.Services;

public sealed partial class NotificacaoAcessoService(
    IIdentityService identity,
    IFilaEmail filaEmail,
    IOptions<FrontEndOptions> frontEnd,
    ILogger<NotificacaoAcessoService> logger) : INotificacaoAcessoService, IScopedDependency
{
    public async Task EnviarConviteAsync(string nome, string email, CancellationToken cancellationToken)
    {
        var link = await GerarLinkAsync(email, cancellationToken);
        if (link is null)
            return;

        // O cadastro já foi gravado: uma falha na fila não deve desfazê-lo. O usuário pode usar "esqueci minha senha".
        try
        {
            await filaEmail.EnfileirarAsync(ModelosEmail.Convite(email, nome, link), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogFalhaAoEnfileirarConvite(logger, ex, email);
        }
    }

    public async Task EnviarRecuperacaoSenhaAsync(string email, CancellationToken cancellationToken)
    {
        var link = await GerarLinkAsync(email, cancellationToken);
        if (link is not null)
            await filaEmail.EnfileirarAsync(ModelosEmail.RecuperacaoSenha(email, link), cancellationToken);
    }

    private async Task<string?> GerarLinkAsync(string email, CancellationToken cancellationToken)
    {
        var token = await identity.GerarTokenDefinicaoSenhaAsync(email, cancellationToken);
        if (token is null)
            return null;

        return $"{frontEnd.Value.UrlDefinicaoSenha}?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Falha ao enfileirar o e-mail de convite para {Email}.")]
    private static partial void LogFalhaAoEnfileirarConvite(ILogger logger, Exception ex, string email);
}
