using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryControll.InfraFramework.DependencyInjection;

public static class RegistroPorConvencaoExtensions
{
    /// <summary>
    /// Registra as classes do assembly marcadas com <see cref="IScopedDependency"/> ou <see cref="ISingletonDependency"/>.
    /// Cada camada chama este método apenas para o PRÓPRIO assembly. Registros explícitos feitos depois prevalecem.
    /// Implementações podem (e devem, fora da Application) ser internal.
    /// Genéricos abertos (ex.: CrudService&lt;T&gt;) são registrados como fallback; uma implementação fechada
    /// (ex.: ColaboradorService : ICrudService&lt;Colaborador&gt;) tem prioridade sobre o genérico.
    /// </summary>
    public static IServiceCollection AdicionarDependenciasPorConvencao(this IServiceCollection services, Assembly assembly)
    {
        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes.AssignableTo<IScopedDependency>(), publicOnly: false)
            .AsImplementedInterfaces(tipo => tipo != typeof(IScopedDependency))
            .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo<ISingletonDependency>(), publicOnly: false)
            .AsImplementedInterfaces(tipo => tipo != typeof(ISingletonDependency))
            .WithSingletonLifetime());

        return services;
    }
}
