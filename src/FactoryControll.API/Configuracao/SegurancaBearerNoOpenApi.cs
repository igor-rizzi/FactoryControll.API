using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace FactoryControll.API.Configuracao;

/// <summary>Documenta o esquema Bearer no OpenAPI para o botão "Authorize" da Swagger UI.</summary>
internal sealed class SegurancaBearerNoOpenApi : IOpenApiDocumentTransformer
{
    private const string Esquema = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Esquema] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token obtido em POST /api/autenticacao/login.",
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(Esquema, document)] = [] });
        return Task.CompletedTask;
    }
}
