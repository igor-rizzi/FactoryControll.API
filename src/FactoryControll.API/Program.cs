using FactoryControll.API.Configuracao;
using FactoryControll.Application;
using FactoryControll.InfraData;
using FactoryControll.InfraData.Inicializacao;
using FactoryControll.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Composition root: o ÚNICO lugar que conhece todas as camadas.
builder.Services
    .AddApplication(builder.Configuration)
    .AddInfraData(builder.Configuration)
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration);

var app = builder.Build();

await app.Services.InicializarBancoDeDadosAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "FactoryControll API"));
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors(ApiConfiguracao.PoliticaCors);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

await app.RunAsync();

/// <summary>Exposto para os testes de integração (WebApplicationFactory&lt;Program&gt;).</summary>
public partial class Program;
