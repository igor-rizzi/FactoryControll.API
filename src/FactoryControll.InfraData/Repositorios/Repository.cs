using FactoryControll.Application.Common.Paginacao;
using FactoryControll.Application.Common.Persistencia;
using FactoryControll.Domain.Common;
using FactoryControll.InfraData.Contexto;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace FactoryControll.InfraData.Repositorios;

/// <summary>
/// Repositório genérico usado por qualquer entidade sem consultas próprias (registrado como IRepository&lt;&gt; aberto).
/// Leituras de listagem são AsNoTracking; ObterPorIdAsync rastreia a entidade para que alterações sejam gravadas.
/// </summary>
internal class Repository<TEntity>(FactoryControllDbContext contexto) : IRepository<TEntity>, IScopedDependency
    where TEntity : Entity
{
    protected FactoryControllDbContext Contexto { get; } = contexto;

    protected DbSet<TEntity> Conjunto => Contexto.Set<TEntity>();

    public Task<TEntity?> ObterPorIdAsync(long id, CancellationToken cancellationToken) =>
        Conjunto.FindAsync([id], cancellationToken).AsTask();

    public Task<bool> ExisteAsync(long id, CancellationToken cancellationToken) =>
        Conjunto.AnyAsync(e => e.Id == id, cancellationToken);

    public Task<ResultadoPaginado<TEntity>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken) =>
        Conjunto.AsNoTracking().OrderBy(e => e.Id).PaginarAsync(pagina, tamanhoPagina, cancellationToken);

    public void Adicionar(TEntity entidade) => Conjunto.Add(entidade);

    public void Remover(TEntity entidade) => Conjunto.Remove(entidade);
}
