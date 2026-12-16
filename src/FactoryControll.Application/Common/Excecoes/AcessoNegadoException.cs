namespace FactoryControll.Application.Common.Excecoes;

/// <summary>O usuário autenticado não pode executar a operação. A API devolve 403.</summary>
public sealed class AcessoNegadoException(string mensagem) : Exception(mensagem);
