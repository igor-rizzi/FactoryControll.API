using System.Globalization;
using System.Security.Claims;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.Application.Identidade.Models;
using FactoryControll.InfraFramework.DependencyInjection;
using FactoryControll.Infrastructure.Autenticacao.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FactoryControll.Infrastructure.Autenticacao.Services;

/// <summary>Emite o JWT com perfis e permissões. As policies da API leem as claims "permissao".</summary>
internal sealed class GeradorTokenJwt(IOptions<JwtOptions> opcoes, TimeProvider relogio) : IGeradorToken, ISingletonDependency
{
    private readonly JsonWebTokenHandler _handler = new();

    public TokenAcesso Gerar(UsuarioAutenticado usuario)
    {
        var configuracao = opcoes.Value;
        var agora = relogio.GetUtcNow();
        var expiraEm = agora.AddMinutes(configuracao.ExpiracaoEmMinutos);

        var claims = new List<Claim>
        {
            new(TiposDeClaim.Subject, usuario.IdentityId),
            new(TiposDeClaim.Nome, usuario.Nome),
            new(TiposDeClaim.Email, usuario.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(usuario.Perfis.Select(p => new Claim(TiposDeClaim.Perfil, p)));
        claims.AddRange(usuario.Permissoes.Select(p => new Claim(TiposDeClaim.Permissao, p)));

        if (usuario.UsuarioId is { } usuarioId)
            claims.Add(new Claim(TiposDeClaim.UsuarioId, usuarioId.ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64));

        if (usuario.ColaboradorId is { } colaboradorId)
            claims.Add(new Claim(TiposDeClaim.ColaboradorId, colaboradorId.ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64));

        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = configuracao.Emissor,
            Audience = configuracao.Audiencia,
            IssuedAt = agora.UtcDateTime,
            NotBefore = agora.UtcDateTime,
            Expires = expiraEm.UtcDateTime,
            SigningCredentials = new SigningCredentials(configuracao.ObterChaveDeAssinatura(), SecurityAlgorithms.HmacSha256),
        });

        return new TokenAcesso(token, expiraEm);
    }
}
