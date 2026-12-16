using FactoryControll.Contracts.Mensageria;
using FactoryControll.InfraFramework.DependencyInjection;
using FactoryControll.Infrastructure.Autenticacao.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryControll.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registra integrações externas: emissão de JWT e mensageria (RabbitMQ).</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Secao))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<RabbitMqOptions>().Bind(configuration.GetSection(RabbitMqOptions.Secao));

        services.AdicionarDependenciasPorConvencao(typeof(DependencyInjection).Assembly);
        return services;
    }
}
