using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Reembolsos.Interfaces;
using FactoryControll.Application.Reembolsos.Models;
using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.Domain.Entities.Reembolsos;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.Application.Reembolsos.Services;

public sealed class ReembolsoService(
    IReembolsoRepository reembolsos,
    IRepository<Colaborador> colaboradores,
    IRepository<TipoDespesa> tiposDespesa,
    IUnitOfWork unitOfWork,
    IUsuarioAtual usuarioAtual,
    TimeProvider relogio) : IReembolsoService, IScopedDependency
{
    private bool VeTodos => usuarioAtual.PossuiPermissao(Permissoes.ReembolsoVisualizar);

    public Task<ResultadoPaginado<ReembolsoResumo>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken)
    {
        long? filtroColaborador = VeTodos ? null : ColaboradorDoUsuarioAtual();
        return reembolsos.ListarResumosAsync(filtroColaborador, pagina, tamanhoPagina, cancellationToken);
    }

    public async Task<ReembolsoResumo> ObterAsync(long id, CancellationToken cancellationToken)
    {
        var resumo = await reembolsos.ObterResumoAsync(id, cancellationToken);
        GarantirVisivel(resumo?.ColaboradorId, id);
        return resumo!;
    }

    public async Task<Comprovante> ObterComprovanteAsync(long id, CancellationToken cancellationToken)
    {
        await ObterAsync(id, cancellationToken);
        return await reembolsos.ObterComprovanteAsync(id, cancellationToken) ?? throw NaoEncontradoException.Para<Reembolso>(id);
    }

    public async Task<ReembolsoResumo> SolicitarAsync(SolicitacaoReembolso solicitacao, CancellationToken cancellationToken)
    {
        // Apenas AcessoTotal pode solicitar em nome de outro colaborador; os demais sempre solicitam para si.
        var colaboradorId = usuarioAtual.PossuiPermissao(Permissoes.AcessoTotal)
            ? solicitacao.ColaboradorId ?? throw new ValidacaoException("colaboradorId", "Informe o colaborador.")
            : ColaboradorDoUsuarioAtual();

        await ValidarReferenciasAsync(colaboradorId, solicitacao.TipoDespesaId, cancellationToken);

        var reembolso = new Reembolso(
            colaboradorId,
            solicitacao.TipoDespesaId,
            solicitacao.Titulo,
            solicitacao.Descricao,
            solicitacao.Valor,
            solicitacao.DataDespesa,
            solicitacao.Comprovante.NomeArquivo,
            solicitacao.Comprovante.ContentType,
            solicitacao.Comprovante.Conteudo,
            relogio.GetUtcNow().UtcDateTime);

        reembolsos.Adicionar(reembolso);
        await unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return await ObterAsync(reembolso.Id, cancellationToken);
    }

    public async Task<ReembolsoResumo> AlterarAsync(long id, AlteracaoReembolso alteracao, CancellationToken cancellationToken)
    {
        var reembolso = await ObterParaAlteracaoAsync(id, cancellationToken);
        await ValidarReferenciasAsync(reembolso.ColaboradorId, alteracao.TipoDespesaId, cancellationToken);

        reembolso.Atualizar(alteracao.TipoDespesaId, alteracao.Titulo, alteracao.Descricao, alteracao.Valor, alteracao.DataDespesa);
        if (alteracao.Comprovante is { } comprovante)
            reembolso.SubstituirComprovante(comprovante.NomeArquivo, comprovante.ContentType, comprovante.Conteudo);

        await unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return await ObterAsync(id, cancellationToken);
    }

    public async Task CancelarAsync(long id, CancellationToken cancellationToken)
    {
        var reembolso = await ObterParaAlteracaoAsync(id, cancellationToken);

        if (!reembolso.PodeSerCancelado)
            throw new RegraDeNegocioException("Somente reembolsos pendentes podem ser cancelados.");

        reembolsos.Remover(reembolso);
        await unitOfWork.SalvarAlteracoesAsync(cancellationToken);
    }

    public Task<ReembolsoResumo> AprovarAsync(long id, CancellationToken cancellationToken) =>
        TransicionarAsync(id, r => r.Aprovar(), cancellationToken);

    public Task<ReembolsoResumo> ReprovarAsync(long id, CancellationToken cancellationToken) =>
        TransicionarAsync(id, r => r.Reprovar(), cancellationToken);

    public Task<ReembolsoResumo> MarcarComoPagoAsync(long id, CancellationToken cancellationToken) =>
        TransicionarAsync(id, r => r.MarcarComoPago(), cancellationToken);

    private async Task<ReembolsoResumo> TransicionarAsync(long id, Action<Reembolso> transicao, CancellationToken cancellationToken)
    {
        var reembolso = await reembolsos.ObterPorIdAsync(id, cancellationToken) ?? throw NaoEncontradoException.Para<Reembolso>(id);
        transicao(reembolso);
        await unitOfWork.SalvarAlteracoesAsync(cancellationToken);
        return await ObterAsync(id, cancellationToken);
    }

    private async Task<Reembolso> ObterParaAlteracaoAsync(long id, CancellationToken cancellationToken)
    {
        var reembolso = await reembolsos.ObterPorIdAsync(id, cancellationToken);

        // Para alterar/cancelar, só o próprio colaborador (ou AcessoTotal).
        var podeAlterarQualquer = usuarioAtual.PossuiPermissao(Permissoes.AcessoTotal);
        if (reembolso is null || (!podeAlterarQualquer && reembolso.ColaboradorId != usuarioAtual.ColaboradorId))
            throw NaoEncontradoException.Para<Reembolso>(id);

        return reembolso;
    }

    private void GarantirVisivel(long? colaboradorDoReembolso, long id)
    {
        if (colaboradorDoReembolso is null || (!VeTodos && colaboradorDoReembolso != usuarioAtual.ColaboradorId))
            throw NaoEncontradoException.Para<Reembolso>(id);
    }

    private long ColaboradorDoUsuarioAtual() =>
        usuarioAtual.ColaboradorId
        ?? throw new AcessoNegadoException("O usuário autenticado não está vinculado a um colaborador.");

    private async Task ValidarReferenciasAsync(long colaboradorId, long tipoDespesaId, CancellationToken cancellationToken)
    {
        var erros = new Dictionary<string, string[]>();

        if (!await colaboradores.ExisteAsync(colaboradorId, cancellationToken))
            erros["colaboradorId"] = ["Colaborador não encontrado."];

        if (!await tiposDespesa.ExisteAsync(tipoDespesaId, cancellationToken))
            erros["tipoDespesaId"] = ["Tipo de despesa não encontrado."];

        if (erros.Count > 0)
            throw new ValidacaoException(erros);
    }
}
