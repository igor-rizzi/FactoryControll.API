namespace FactoryControll.Application.Common.Excecoes;

/// <summary>O recurso solicitado não existe (ou o usuário não pode saber que existe). A API devolve 404.</summary>
public sealed class NaoEncontradoException(string mensagem) : Exception(mensagem)
{
    public static NaoEncontradoException Para<T>(long id) => new($"{typeof(T).Name} {id} não encontrado(a).");
}
