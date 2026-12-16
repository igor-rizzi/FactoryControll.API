using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Domain.Common;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.Application.Crud.Services;

public class CrudService<TEntity>(IRepository<TEntity> repositorio, IUnitOfWork unitOfWork)
    : ICrudService<TEntity>, IScopedDependency
    where TEntity : Entity
{
    protected IRepository<TEntity> Repositorio { get; } = repositorio;

    protected IUnitOfWork UnitOfWork { get; } = unitOfWork;

    public virtual Task<ResultadoPaginado<TEntity>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken) =>
        Repositorio.ListarAsync(pagina, tamanhoPagina, cancellationToken);

    public virtual async Task<TEntity> ObterPorIdAsync(long id, CancellationToken cancellationToken) =>
        await Repositorio.ObterPorIdAsync(id, cancellationToken) ?? throw NaoEncontradoException.Para<TEntity>(id);

    public virtual async Task<TEntity> InserirAsync(TEntity entidade, CancellationToken cancellationToken)
    {
        await ValidarAntesDeSalvarAsync(entidade, cancellationToken);
        Repositorio.Adicionar(entidade);
        await UnitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return entidade;
    }

    public virtual async Task<TEntity> AtualizarAsync(long id, Action<TEntity> aplicarAlteracoes, CancellationToken cancellationToken)
    {
        var entidade = await ObterPorIdAsync(id, cancellationToken);
        aplicarAlteracoes(entidade);
        await ValidarAntesDeSalvarAsync(entidade, cancellationToken);
        await UnitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return entidade;
    }

    public virtual async Task RemoverAsync(long id, CancellationToken cancellationToken)
    {
        var entidade = await ObterPorIdAsync(id, cancellationToken);
        Repositorio.Remover(entidade);
        await UnitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    /// <summary>
    /// Ponto de extensão para validações que dependem do banco (referências existentes, unicidade com mensagem amigável).
    /// Executado em Inserir e Atualizar antes de gravar. Lance ValidacaoException ou ConflitoException.
    /// </summary>
    protected virtual Task ValidarAntesDeSalvarAsync(TEntity entidade, CancellationToken cancellationToken) => Task.CompletedTask;
}
