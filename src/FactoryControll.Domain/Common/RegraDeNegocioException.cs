namespace FactoryControll.Domain.Common;

/// <summary>Lançada quando uma operação viola uma regra (invariante) do domínio. A API devolve 422.</summary>
public sealed class RegraDeNegocioException(string mensagem) : Exception(mensagem);
