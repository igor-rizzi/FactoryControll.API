using FactoryControll.Application.Common.Models;
using FactoryControll.Domain.Common;

namespace FactoryControll.Application.Crud.Interfaces;

/// <summary>
/// Casos de uso de cadastro (CRUD). A implementação genérica <see cref="Services.CrudService{TEntity}"/> atende entidades simples;
/// para regras específicas, crie uma classe que herde de CrudService e sobrescreva os métodos (ex.: ColaboradorService).
/// </summary>
public interface ICrudService<TEntity> where TEntity : Entity
{
    Task<ResultadoPaginado<TEntity>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    /// <exception cref="Common.Excecoes.NaoEncontradoException">Quando não existe.</exception>
    Task<TEntity> ObterPorIdAsync(long id, CancellationToken cancellationToken);

    Task<TEntity> InserirAsync(TEntity entidade, CancellationToken cancellationToken);

    /// <summary>Carrega a entidade, aplica as alterações (métodos de domínio) e grava.</summary>
    Task<TEntity> AtualizarAsync(long id, Action<TEntity> aplicarAlteracoes, CancellationToken cancellationToken);

    Task RemoverAsync(long id, CancellationToken cancellationToken);
}
