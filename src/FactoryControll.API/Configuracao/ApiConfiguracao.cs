using System.Text.Json.Serialization;
using FactoryControll.API.Common.Erros;
using FactoryControll.API.Common.Validacao;
using FactoryControll.InfraFramework.DependencyInjection;
using FluentValidation;

namespace FactoryControll.API.Configuracao;

internal static class ApiConfiguracao
{
    public const string PoliticaCors = "front-end";

    /// <summary>Registra tudo o que é da camada HTTP. As demais camadas têm o próprio Add* (composition root no Program).</summary>
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers(options => options.Filters.Add<FiltroDeValidacao>())
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddValidatorsFromAssemblyContaining<Program>(includeInternalTypes: true);

        services.AddProblemDetails();
        services.AddExceptionHandler<TratadorGlobalDeExcecoes>();

        services.AddHttpContextAccessor();
        services.AddAutenticacaoEAutorizacao();
        services.AddLimiteDeRequisicoes(configuration);

        var origens = configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? [];
        services.AddCors(options => options.AddPolicy(PoliticaCors, policy => policy
            .WithOrigins(origens)
            .AllowAnyHeader()
            .AllowAnyMethod()));

        services.AddOpenApi(options => options.AddDocumentTransformer<SegurancaBearerNoOpenApi>());
        services.AddHealthChecks();

        services.AdicionarDependenciasPorConvencao(typeof(Program).Assembly);
        return services;
    }
}
