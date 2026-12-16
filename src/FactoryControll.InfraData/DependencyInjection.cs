using FactoryControll.InfraData.Contexto;
using FactoryControll.InfraData.Identidade;
using FactoryControll.InfraData.Inicializacao;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FactoryControll.InfraData;

public static class DependencyInjection
{
    public const string NomeConnectionString = "FactoryControllDbContext";

    /// <summary>Registra persistência (EF Core + PostgreSQL), ASP.NET Core Identity e o health check do banco.</summary>
    public static IServiceCollection AddInfraData(this IServiceCollection services, IConfiguration configuration)
    {
        // Lida na criação do contexto (e não no registro) para respeitar fontes de configuração adicionadas depois.
        services.AddDbContext<FactoryControllDbContext>((provedor, options) => options
            .UseNpgsql(
                provedor.GetRequiredService<IConfiguration>().GetConnectionString(NomeConnectionString)
                ?? throw new InvalidOperationException($"A connection string '{NomeConnectionString}' não foi configurada."))
            // Falhas de SaveChanges viram ConflitoException (409) no UnitOfWork ou são registradas pelo tratador global
            // da API; o log de erro do próprio EF seria duplicado (e dispararia alertas para conflitos esperados).
            .ConfigureWarnings(w => w.Log((CoreEventId.SaveChangesFailed, LogLevel.Debug))));

        services.AddIdentityCore<UsuarioIdentity>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<FactoryControllDbContext>()
            .AddErrorDescriber<MensagensIdentityPtBr>()
            .AddDefaultTokenProviders();

        // Prazo do link de convite/recuperação (o e-mail informa "24 horas").
        services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromHours(24));

        services.AddOptions<BancoDeDadosOptions>().Bind(configuration.GetSection(BancoDeDadosOptions.Secao));
        services.AddOptions<SeedAdminOptions>().Bind(configuration.GetSection(SeedAdminOptions.Secao));

        services.AddHealthChecks().AddDbContextCheck<FactoryControllDbContext>("banco-de-dados");

        services.AdicionarDependenciasPorConvencao(typeof(DependencyInjection).Assembly);
        return services;
    }
}
