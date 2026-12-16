using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.Application.Identidade.Models;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.Application.Identidade.Services;

public sealed class AutenticacaoService(IIdentityService identity, IGeradorToken geradorToken)
    : IAutenticacaoService, IScopedDependency
{
    public async Task<TokenAcesso?> EntrarAsync(string email, string senha, CancellationToken cancellationToken)
    {
        var usuario = await identity.AutenticarAsync(email, senha, cancellationToken);
        return usuario is null ? null : geradorToken.Gerar(usuario);
    }
}
