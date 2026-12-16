using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.Application.Identidade.Services;

public sealed class RecuperacaoSenhaService(IIdentityService identity, INotificacaoAcessoService notificacoes)
    : IRecuperacaoSenhaService, IScopedDependency
{
    public Task SolicitarAsync(string email, CancellationToken cancellationToken) =>
        notificacoes.EnviarRecuperacaoSenhaAsync(email, cancellationToken);

    public Task RedefinirAsync(string email, string token, string novaSenha, CancellationToken cancellationToken) =>
        identity.DefinirSenhaAsync(email, token, novaSenha, cancellationToken);
}
