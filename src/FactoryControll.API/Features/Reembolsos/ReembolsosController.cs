using FactoryControll.API.Common.Paginacao;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Reembolsos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Reembolsos;

/// <summary>
/// Controller explícito: reembolso tem fluxo próprio (solicitar, aprovar, reprovar, pagar) e escopo por usuário.
/// O controller só traduz HTTP &lt;-&gt; Application; regras e escopo de dados ficam no IReembolsoService.
/// </summary>
[ApiController]
[Route("api/reembolsos")]
public sealed class ReembolsosController(IReembolsoService servico) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Permissoes.ReembolsoListar)]
    public async Task<ActionResult<ResultadoPaginado<ReembolsoResponse>>> Listar(
        [FromQuery] ParametrosPaginacao paginacao, CancellationToken cancellationToken)
    {
        var pagina = await servico.ListarAsync(paginacao.Pagina, paginacao.TamanhoPagina, cancellationToken);
        return pagina.Mapear(r => r.ParaResposta());
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissoes.ReembolsoListar)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReembolsoResponse>> Obter(long id, CancellationToken cancellationToken) =>
        (await servico.ObterAsync(id, cancellationToken)).ParaResposta();

    [HttpGet("{id:long}/comprovante")]
    [Authorize(Policy = Permissoes.ReembolsoListar)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BaixarComprovante(long id, CancellationToken cancellationToken)
    {
        var comprovante = await servico.ObterComprovanteAsync(id, cancellationToken);
        return File(comprovante.Conteudo, comprovante.ContentType, comprovante.NomeArquivo);
    }

    [HttpPost]
    [Authorize(Policy = Permissoes.ReembolsoCriar)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReembolsoResponse>> Solicitar(SolicitarReembolsoRequest requisicao, CancellationToken cancellationToken)
    {
        var criado = await servico.SolicitarAsync(requisicao.ParaComando(), cancellationToken);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado.ParaResposta());
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissoes.ReembolsoEditar)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReembolsoResponse>> Alterar(long id, AlterarReembolsoRequest requisicao, CancellationToken cancellationToken) =>
        (await servico.AlterarAsync(id, requisicao.ParaComando(), cancellationToken)).ParaResposta();

    /// <summary>Cancela (remove) um reembolso ainda pendente.</summary>
    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissoes.ReembolsoCancelar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancelar(long id, CancellationToken cancellationToken)
    {
        await servico.CancelarAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:long}/aprovar")]
    [Authorize(Policy = Permissoes.ReembolsoAprovar)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReembolsoResponse>> Aprovar(long id, CancellationToken cancellationToken) =>
        (await servico.AprovarAsync(id, cancellationToken)).ParaResposta();

    [HttpPost("{id:long}/reprovar")]
    [Authorize(Policy = Permissoes.ReembolsoAprovar)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReembolsoResponse>> Reprovar(long id, CancellationToken cancellationToken) =>
        (await servico.ReprovarAsync(id, cancellationToken)).ParaResposta();

    [HttpPost("{id:long}/pagar")]
    [Authorize(Policy = Permissoes.AcessoTotal)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReembolsoResponse>> MarcarComoPago(long id, CancellationToken cancellationToken) =>
        (await servico.MarcarComoPagoAsync(id, cancellationToken)).ParaResposta();
}
