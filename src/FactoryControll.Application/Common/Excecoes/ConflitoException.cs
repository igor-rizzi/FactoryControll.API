namespace FactoryControll.Application.Common.Excecoes;

/// <summary>A operação conflita com o estado atual dos dados (duplicidade, registro em uso). A API devolve 409.</summary>
public sealed class ConflitoException(string mensagem, Exception? causa = null) : Exception(mensagem, causa);
