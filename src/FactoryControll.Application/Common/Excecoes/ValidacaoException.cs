namespace FactoryControll.Application.Common.Excecoes;

/// <summary>Dados de entrada inválidos detectados na camada de aplicação. A API devolve 400 com os erros por campo.</summary>
public sealed class ValidacaoException(IReadOnlyDictionary<string, string[]> erros)
    : Exception("Um ou mais campos são inválidos.")
{
    public ValidacaoException(string campo, string mensagem)
        : this(new Dictionary<string, string[]> { [campo] = [mensagem] })
    {
    }

    public IReadOnlyDictionary<string, string[]> Erros { get; } = erros;
}
