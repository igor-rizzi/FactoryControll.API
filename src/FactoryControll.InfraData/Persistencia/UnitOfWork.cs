using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Application.Common.Persistencia;
using FactoryControll.InfraData.Contexto;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FactoryControll.InfraData.Persistencia;

/// <summary>
/// Grava as alterações do DbContext (scoped, compartilhado por repositórios e Identity) e traduz erros de banco
/// para exceções da Application. Não habilite EnableRetryOnFailure sem revisar ExecutarEmTransacaoAsync.
/// </summary>
internal sealed class UnitOfWork(FactoryControllDbContext contexto) : IUnitOfWork, IScopedDependency
{
    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await contexto.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConflitoException("O registro foi alterado ou removido por outra operação. Recarregue e tente novamente.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflitoException("Já existe um registro com estes dados.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new ConflitoException("O registro está vinculado a outros cadastros.", ex);
        }
    }

    public async Task<T> ExecutarEmTransacaoAsync<T>(Func<CancellationToken, Task<T>> operacao, CancellationToken cancellationToken)
    {
        if (contexto.Database.CurrentTransaction is not null)
            return await operacao(cancellationToken);

        await using var transacao = await contexto.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var resultado = await operacao(cancellationToken);
            await transacao.CommitAsync(cancellationToken);
            return resultado;
        }
        catch
        {
            await transacao.RollbackAsync(CancellationToken.None);
            contexto.ChangeTracker.Clear(); // o rastreador não reflete mais o banco
            throw;
        }
    }
}
