using System.Security.Claims;
using FactoryControll.Application.Common.Autorizacao;

namespace FactoryControll.API.Common.Seguranca;

internal static class ClaimsPrincipalExtensions
{
    /// <summary>Verdadeiro se o usuário tem a permissão ou AcessoTotal. Mesma regra das policies de autorização.</summary>
    public static bool PossuiPermissao(this ClaimsPrincipal principal, string permissao) =>
        principal.HasClaim(TiposDeClaim.Permissao, permissao) || principal.HasClaim(TiposDeClaim.Permissao, Permissoes.AcessoTotal);
}
