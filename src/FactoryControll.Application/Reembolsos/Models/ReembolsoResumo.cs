using FactoryControll.Domain.Entities.Reembolsos.Enums;

namespace FactoryControll.Application.Reembolsos.Models;

/// <summary>Modelo de leitura de reembolso SEM o arquivo do comprovante (que é baixado separadamente).</summary>
public sealed record ReembolsoResumo(
    long Id,
    long ColaboradorId,
    long TipoDespesaId,
    string Titulo,
    string Descricao,
    decimal Valor,
    DateOnly DataDespesa,
    StatusReembolso Status,
    DateTime DataCriacao,
    string ComprovanteNomeArquivo,
    string ComprovanteContentType);
