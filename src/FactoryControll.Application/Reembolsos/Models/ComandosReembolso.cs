namespace FactoryControll.Application.Reembolsos.Models;

/// <summary>Dados para solicitar um reembolso. ColaboradorId só é considerado para quem tem AcessoTotal.</summary>
public sealed record SolicitacaoReembolso(
    long? ColaboradorId,
    long TipoDespesaId,
    string Titulo,
    string Descricao,
    decimal Valor,
    DateOnly DataDespesa,
    Comprovante Comprovante);

/// <summary>Dados editáveis de um reembolso pendente. Comprovante nulo mantém o atual.</summary>
public sealed record AlteracaoReembolso(
    long TipoDespesaId,
    string Titulo,
    string Descricao,
    decimal Valor,
    DateOnly DataDespesa,
    Comprovante? Comprovante);
