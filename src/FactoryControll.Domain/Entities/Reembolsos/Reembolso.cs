using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.Domain.Entities.Reembolsos.Enums;

namespace FactoryControll.Domain.Entities.Reembolsos;

/// <summary>
/// Solicitação de reembolso. O ciclo de vida é controlado aqui:
/// Pendente → Aprovado → Pago, ou Pendente → Reprovado. Só é possível editar ou cancelar enquanto pendente.
/// </summary>
public sealed class Reembolso : Entity
{
    public const int TituloTamanhoMaximo = 200;
    public const int DescricaoTamanhoMaximo = 1000;
    public const int ComprovanteNomeArquivoTamanhoMaximo = 255;
    public const int ComprovanteContentTypeTamanhoMaximo = 100;

    private Reembolso() { }

    public Reembolso(long colaboradorId, long tipoDespesaId, string titulo, string descricao, decimal valor,
        DateOnly dataDespesa, string comprovanteNomeArquivo, string comprovanteContentType, byte[] comprovanteConteudo,
        DateTime criadoEmUtc)
    {
        ColaboradorId = Guarda.IdentificadorValido(colaboradorId, "Colaborador");
        DefinirDados(tipoDespesaId, titulo, descricao, valor, dataDespesa);
        DefinirComprovante(comprovanteNomeArquivo, comprovanteContentType, comprovanteConteudo);
        Status = StatusReembolso.PendenteAprovacaoFinanceira;
        DataCriacao = criadoEmUtc;
    }

    public string Titulo { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public decimal Valor { get; private set; }

    public DateOnly DataDespesa { get; private set; }

    public string ComprovanteNomeArquivo { get; private set; } = string.Empty;

    public string ComprovanteContentType { get; private set; } = string.Empty;

    public byte[] ComprovanteConteudo { get; private set; } = [];

    public StatusReembolso Status { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public long ColaboradorId { get; private set; }

    public long TipoDespesaId { get; private set; }

    public Colaborador? Colaborador { get; private set; }

    public TipoDespesa? TipoDespesa { get; private set; }

    public bool PodeSerCancelado => Status == StatusReembolso.PendenteAprovacaoFinanceira;

    public void Atualizar(long tipoDespesaId, string titulo, string descricao, decimal valor, DateOnly dataDespesa)
    {
        GarantirPendente("editado");
        DefinirDados(tipoDespesaId, titulo, descricao, valor, dataDespesa);
    }

    public void SubstituirComprovante(string nomeArquivo, string contentType, byte[] conteudo)
    {
        GarantirPendente("editado");
        DefinirComprovante(nomeArquivo, contentType, conteudo);
    }

    private void DefinirComprovante(string nomeArquivo, string contentType, byte[] conteudo)
    {
        if (conteudo is null || conteudo.Length == 0)
            throw new RegraDeNegocioException("O comprovante é obrigatório.");

        ComprovanteNomeArquivo = Guarda.TextoObrigatorio(nomeArquivo, "Nome do arquivo do comprovante", ComprovanteNomeArquivoTamanhoMaximo);
        ComprovanteContentType = Guarda.TextoObrigatorio(contentType, "Tipo do comprovante", ComprovanteContentTypeTamanhoMaximo);
        ComprovanteConteudo = conteudo;
    }

    public void Aprovar()
    {
        GarantirPendente("aprovado");
        Status = StatusReembolso.Aprovado;
    }

    public void Reprovar()
    {
        GarantirPendente("reprovado");
        Status = StatusReembolso.Reprovado;
    }

    public void MarcarComoPago()
    {
        if (Status != StatusReembolso.Aprovado)
            throw new RegraDeNegocioException("Somente reembolsos aprovados podem ser marcados como pagos.");

        Status = StatusReembolso.Pago;
    }

    private void DefinirDados(long tipoDespesaId, string titulo, string descricao, decimal valor, DateOnly dataDespesa)
    {
        if (valor <= 0)
            throw new RegraDeNegocioException("O valor do reembolso deve ser maior que zero.");

        TipoDespesaId = Guarda.IdentificadorValido(tipoDespesaId, "Tipo de despesa");
        Titulo = Guarda.TextoObrigatorio(titulo, "Título", TituloTamanhoMaximo);
        Descricao = Guarda.TextoObrigatorio(descricao, "Descrição", DescricaoTamanhoMaximo);
        Valor = valor;
        DataDespesa = dataDespesa;
    }

    private void GarantirPendente(string acao)
    {
        if (Status != StatusReembolso.PendenteAprovacaoFinanceira)
            throw new RegraDeNegocioException($"Somente reembolsos pendentes podem ser {acao}s.");
    }
}
