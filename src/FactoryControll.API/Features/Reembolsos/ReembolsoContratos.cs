using FactoryControll.Domain.Entities.Reembolsos.Enums;

namespace FactoryControll.API.Features.Reembolsos;

/// <summary>
/// Solicitação de reembolso. ColaboradorId só é considerado para administradores; os demais usuários
/// sempre solicitam em nome próprio. O comprovante vai em Base64 (PDF, PNG ou JPEG, até 5 MB).
/// </summary>
public sealed record SolicitarReembolsoRequest(
    long? ColaboradorId,
    long TipoDespesaId,
    string Titulo,
    string Descricao,
    decimal Valor,
    DateOnly DataDespesa,
    string ComprovanteNomeArquivo,
    string ComprovanteContentType,
    byte[] ComprovanteConteudo);

/// <summary>Alteração de reembolso pendente. Envie os três campos do comprovante para substituí-lo, ou nenhum para mantê-lo.</summary>
public sealed record AlterarReembolsoRequest(
    long TipoDespesaId,
    string Titulo,
    string Descricao,
    decimal Valor,
    DateOnly DataDespesa,
    string? ComprovanteNomeArquivo = null,
    string? ComprovanteContentType = null,
    byte[]? ComprovanteConteudo = null);

public sealed record ReembolsoResponse(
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
