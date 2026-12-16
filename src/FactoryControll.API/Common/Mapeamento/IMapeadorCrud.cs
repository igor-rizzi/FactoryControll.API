namespace FactoryControll.API.Common.Mapeamento;

/// <summary>
/// Converte entre a entidade e os contratos HTTP de um cadastro. Mapeamento MANUAL e explícito (sem AutoMapper):
/// o compilador acusa campos novos e a criação/alteração passa pelos construtores e métodos do domínio.
/// Implementações são registradas por convenção (marque com ISingletonDependency).
/// </summary>
public interface IMapeadorCrud<TEntity, in TRequest, out TResponse>
{
    TResponse ParaResposta(TEntity entidade);

    TEntity Criar(TRequest requisicao);

    void Aplicar(TRequest requisicao, TEntity entidade);
}
