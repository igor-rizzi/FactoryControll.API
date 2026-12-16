using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;

namespace FactoryControll.API.Configuracao;

internal static class LimiteDeRequisicoesConfiguracao
{
    /// <summary>Protege login/recuperação de senha contra força bruta e abuso de envio de e-mails (429 ao exceder).</summary>
    public static IServiceCollection AddLimiteDeRequisicoes(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<LimiteDeRequisicoesOptions>().Bind(configuration.GetSection(LimiteDeRequisicoesOptions.Secao));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(LimiteDeRequisicoesOptions.PoliticaAutenticacao, http =>
            {
                var limite = http.RequestServices.GetRequiredService<IOptions<LimiteDeRequisicoesOptions>>().Value.Autenticacao;
                return RateLimitPartition.GetFixedWindowLimiter(
                    http.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = limite.RequisicoesPorMinuto,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                    });
            });
        });

        return services;
    }
}
