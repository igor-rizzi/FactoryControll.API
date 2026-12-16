using FactoryControll.Application.Reembolsos.Models;

namespace FactoryControll.API.Features.Reembolsos;

/// <summary>Mapeamento manual entre os contratos HTTP e os comandos/modelos de leitura da Application.</summary>
internal static class ReembolsoMapper
{
    public static SolicitacaoReembolso ParaComando(this SolicitarReembolsoRequest r) => new(
        r.ColaboradorId, r.TipoDespesaId, r.Titulo, r.Descricao, r.Valor, r.DataDespesa,
        new Comprovante(r.ComprovanteNomeArquivo, r.ComprovanteContentType, r.ComprovanteConteudo));

    public static AlteracaoReembolso ParaComando(this AlterarReembolsoRequest r) => new(
        r.TipoDespesaId, r.Titulo, r.Descricao, r.Valor, r.DataDespesa,
        AlterarReembolsoRequestValidator.SubstituiComprovante(r)
            ? new Comprovante(r.ComprovanteNomeArquivo!, r.ComprovanteContentType!, r.ComprovanteConteudo!)
            : null);

    public static ReembolsoResponse ParaResposta(this ReembolsoResumo r) => new(
        r.Id, r.ColaboradorId, r.TipoDespesaId, r.Titulo, r.Descricao, r.Valor, r.DataDespesa, r.Status,
        r.DataCriacao, r.ComprovanteNomeArquivo, r.ComprovanteContentType);
}
