using FactoryControll.Domain.Common;
using FactoryControll.InfraData.Identidade;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FactoryControll.InfraData.Contexto;

/// <summary>
/// Contexto único da aplicação (domínio + tabelas do ASP.NET Core Identity).
/// O mapeamento fica em <c>Configuracoes/</c> (Fluent API); as entidades de domínio não têm atributos de persistência.
/// </summary>
public sealed class FactoryControllDbContext(DbContextOptions<FactoryControllDbContext> options)
    : IdentityDbContext<UsuarioIdentity>(options)
{
    /// <summary>Shadow property mapeada para a coluna de sistema <c>xmin</c> do PostgreSQL (concorrência otimista).</summary>
    internal const string Versao = "Versao";

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(FactoryControllDbContext).Assembly);

        // Toda entidade de domínio ganha controle de concorrência otimista: duas alterações simultâneas
        // no mesmo registro geram DbUpdateConcurrencyException (409) em vez de "a última vence".
        foreach (var entidade in builder.Model.GetEntityTypes().Where(t => typeof(Entity).IsAssignableFrom(t.ClrType)))
            builder.Entity(entidade.ClrType).Property<uint>(Versao).IsRowVersion();
    }
}
