using FactoryControll.Application.Common.Paginacao;
using FactoryControll.Domain.Common;

namespace FactoryControll.Application.Common.Persistencia;

/// <summary>
/// Repositório genérico. Retorna dados materializados (nunca IQueryable) para que regras de consulta
/// não vazem para fora da infraestrutura. Consultas específicas vão em interfaces derivadas (ex.: IUsuarioRepository).
/// As alterações só são gravadas por <see cref="IUnitOfWork.SalvarAlteracoesAsync"/>.
/// </summary>
public interface IRepository<TEntity> where TEntity : Entity
{
    Task<TEntity?> ObterPorIdAsync(long id, CancellationToken cancellationToken);

    Task<bool> ExisteAsync(long id, CancellationToken cancellationToken);

    Task<ResultadoPaginado<TEntity>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    void Adicionar(TEntity entidade);

    void Remover(TEntity entidade);
}
