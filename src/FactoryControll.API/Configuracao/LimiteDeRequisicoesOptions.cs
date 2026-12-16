namespace FactoryControll.API.Configuracao;

/// <summary>Limites por IP dos endpoints públicos sensíveis (seção "RateLimiting").</summary>
internal sealed class LimiteDeRequisicoesOptions
{
    public const string Secao = "RateLimiting";

    public const string PoliticaAutenticacao = "autenticacao";

    public LimiteAutenticacao Autenticacao { get; init; } = new();

    internal sealed class LimiteAutenticacao
    {
        public int RequisicoesPorMinuto { get; init; } = 10;
    }
}
