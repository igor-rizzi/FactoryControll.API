using System.Globalization;
using System.Security.Claims;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Application.Common.Seguranca;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.API.Common.Seguranca;

/// <summary>Lê o usuário autenticado das claims do JWT da requisição atual.</summary>
internal sealed class UsuarioAtual(IHttpContextAccessor httpContextAccessor) : IUsuarioAtual, IScopedDependency
{
    private ClaimsPrincipal Principal => httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal();

    public long? ColaboradorId =>
        long.TryParse(Principal.FindFirstValue(TiposDeClaim.ColaboradorId), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;

    public bool PossuiPermissao(string permissao) => Principal.PossuiPermissao(permissao);
}
