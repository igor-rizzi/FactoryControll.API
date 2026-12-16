namespace FactoryControll.Application.Common.Persistencia;

public interface IUnitOfWork
{
    /// <summary>Grava as alterações pendentes. Violações de unicidade/integridade viram ConflitoException.</summary>
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Executa a operação dentro de uma transação de banco (commit no sucesso, rollback em exceção).
    /// Chamadas aninhadas reaproveitam a transação já aberta.
    /// </summary>
    Task<T> ExecutarEmTransacaoAsync<T>(Func<CancellationToken, Task<T>> operacao, CancellationToken cancellationToken);
}
