using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FactoryControll.InfraData.Contexto;

/// <summary>
/// Usado SOMENTE pelas ferramentas do EF (dotnet ef migrations ...). Gerar migrations não exige um banco acessível;
/// para aplicar via CLI, defina a variável de ambiente ConnectionStrings__FactoryControllDbContext.
/// </summary>
internal sealed class FactoryControllDbContextFactory : IDesignTimeDbContextFactory<FactoryControllDbContext>
{
    private const string ConexaoLocalPadrao = "Host=localhost;Port=5432;Database=FactoryControllDb;Username=postgres;Password=postgres";

    public FactoryControllDbContext CreateDbContext(string[] args)
    {
        var conexao = Environment.GetEnvironmentVariable("ConnectionStrings__FactoryControllDbContext") ?? ConexaoLocalPadrao;

        var options = new DbContextOptionsBuilder<FactoryControllDbContext>()
            .UseNpgsql(conexao)
            .Options;

        return new FactoryControllDbContext(options);
    }
}
