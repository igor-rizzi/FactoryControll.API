using FactoryControll.Application.Common.Configuracoes;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryControll.Application;

public static class DependencyInjection
{
    /// <summary>Registra os casos de uso da camada (por convenção) e suas configurações.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AdicionarDependenciasPorConvencao(typeof(DependencyInjection).Assembly);
        services.AddSingleton(TimeProvider.System);

        services.AddOptions<FrontEndOptions>()
            .Bind(configuration.GetSection(FrontEndOptions.Secao))
            .Validate(o => Uri.IsWellFormedUriString(o.UrlDefinicaoSenha, UriKind.Absolute),
                "FrontEnd:UrlDefinicaoSenha deve ser uma URL absoluta.")
            .ValidateOnStart();

        return services;
    }
}
