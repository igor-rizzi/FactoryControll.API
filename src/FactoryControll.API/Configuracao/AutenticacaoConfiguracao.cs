using FactoryControll.API.Common.Seguranca;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Infrastructure.Autenticacao.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FactoryControll.API.Configuracao;

internal static class AutenticacaoConfiguracao
{
    /// <summary>
    /// JWT Bearer + uma policy por permissão (<see cref="Permissoes"/>). Toda rota exige autenticação por padrão
    /// (FallbackPolicy); rotas públicas precisam de [AllowAnonymous] explícito.
    /// </summary>
    public static IServiceCollection AddAutenticacaoEAutorizacao(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false; // mantém os nomes curtos das claims ("sub", "role", "permissao")
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Value.Emissor,
                    ValidateAudience = true,
                    ValidAudience = jwt.Value.Audiencia,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = jwt.Value.ObterChaveDeAssinatura(),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = TiposDeClaim.Nome,
                    RoleClaimType = TiposDeClaim.Perfil,
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        services.AddAuthorization(options =>
        {
            foreach (var permissao in Permissoes.Todas)
                options.AddPolicy(permissao, policy => policy
                    .RequireAuthenticatedUser()
                    .RequireAssertion(contexto => contexto.User.PossuiPermissao(permissao)));
        });

        return services;
    }
}
