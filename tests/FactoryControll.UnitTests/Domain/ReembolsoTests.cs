using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Reembolsos;
using FactoryControll.Domain.Entities.Reembolsos.Enums;

namespace FactoryControll.UnitTests.Domain;

public class ReembolsoTests
{
    private static readonly DateTime CriadoEm = new(2026, 3, 10, 14, 0, 0, DateTimeKind.Utc);

    private static Reembolso NovoReembolso(decimal valor = 150.75m, byte[]? conteudo = null) =>
        new(
            colaboradorId: 7,
            tipoDespesaId: 3,
            titulo: "  Táxi para o cliente  ",
            descricao: "Deslocamento até a fábrica",
            valor: valor,
            dataDespesa: new DateOnly(2026, 3, 9),
            comprovanteNomeArquivo: "recibo.pdf",
            comprovanteContentType: "application/pdf",
            comprovanteConteudo: conteudo ?? [1, 2, 3],
            criadoEmUtc: CriadoEm);

    [Fact]
    public void Novo_reembolso_comeca_pendente_com_data_de_criacao_informada()
    {
        var reembolso = NovoReembolso();

        Assert.Equal(StatusReembolso.PendenteAprovacaoFinanceira, reembolso.Status);
        Assert.Equal(CriadoEm, reembolso.DataCriacao);
        Assert.Equal("Táxi para o cliente", reembolso.Titulo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Valor_deve_ser_positivo(decimal valor)
    {
        Assert.Throws<RegraDeNegocioException>(() => NovoReembolso(valor: valor));
    }

    [Fact]
    public void Comprovante_vazio_nao_e_aceito()
    {
        Assert.Throws<RegraDeNegocioException>(() => NovoReembolso(conteudo: []));
    }

    [Fact]
    public void Aprovar_reembolso_pendente_muda_status_para_aprovado()
    {
        var reembolso = NovoReembolso();

        reembolso.Aprovar();

        Assert.Equal(StatusReembolso.Aprovado, reembolso.Status);
    }

    [Fact]
    public void Reprovar_reembolso_pendente_muda_status_para_reprovado()
    {
        var reembolso = NovoReembolso();

        reembolso.Reprovar();

        Assert.Equal(StatusReembolso.Reprovado, reembolso.Status);
    }

    [Fact]
    public void Nao_e_possivel_aprovar_reembolso_ja_reprovado()
    {
        var reembolso = NovoReembolso();
        reembolso.Reprovar();

        Assert.Throws<RegraDeNegocioException>(reembolso.Aprovar);
        Assert.Equal(StatusReembolso.Reprovado, reembolso.Status);
    }

    [Fact]
    public void So_reembolso_aprovado_pode_ser_marcado_como_pago()
    {
        var pendente = NovoReembolso();
        Assert.Throws<RegraDeNegocioException>(pendente.MarcarComoPago);

        var aprovado = NovoReembolso();
        aprovado.Aprovar();
        aprovado.MarcarComoPago();

        Assert.Equal(StatusReembolso.Pago, aprovado.Status);
    }

    [Fact]
    public void Reembolso_que_saiu_de_pendente_nao_pode_ser_editado()
    {
        var reembolso = NovoReembolso();
        reembolso.Aprovar();

        Assert.Throws<RegraDeNegocioException>(() => reembolso.Atualizar(
            tipoDespesaId: 3,
            titulo: "Outro",
            descricao: "Outra",
            valor: 10m,
            dataDespesa: new DateOnly(2026, 3, 9)));
    }

    [Fact]
    public void Somente_reembolso_pendente_pode_ser_cancelado()
    {
        var pendente = NovoReembolso();
        var aprovado = NovoReembolso();
        aprovado.Aprovar();

        Assert.True(pendente.PodeSerCancelado);
        Assert.False(aprovado.PodeSerCancelado);
    }
}
