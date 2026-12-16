using FactoryControll.API.Common.Mapeamento;
using FactoryControll.API.Common.Paginacao;
using FactoryControll.Application.Common.Paginacao;
using FactoryControll.Application.Crud;
using FactoryControll.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Common.Controllers;

/// <summary>
/// Endpoints REST padrão de um cadastro: GET (paginado), GET /{id}, POST (201 + Location), PUT /{id}, DELETE /{id} (204).
/// Para um cadastro novo basta herdar, definir [Route] e [Authorize] e criar os contratos, o mapeador e o validador.
/// Recursos com fluxo próprio (ex.: reembolsos) usam um controller explícito.
/// </summary>
[ApiController]
public abstract class CrudController<TEntity, TRequest, TResponse>(
    ICrudService<TEntity> servico,
    IMapeadorCrud<TEntity, TRequest, TResponse> mapeador) : ControllerBase
    where TEntity : Entity
{
    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<TResponse>>> Listar(
        [FromQuery] ParametrosPaginacao paginacao, CancellationToken cancellationToken)
    {
        var pagina = await servico.ListarAsync(paginacao.Pagina, paginacao.TamanhoPagina, cancellationToken);
        return pagina.Mapear(mapeador.ParaResposta);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TResponse>> Obter(long id, CancellationToken cancellationToken) =>
        mapeador.ParaResposta(await servico.ObterPorIdAsync(id, cancellationToken));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TResponse>> Criar(TRequest requisicao, CancellationToken cancellationToken)
    {
        var entidade = await servico.InserirAsync(mapeador.Criar(requisicao), cancellationToken);
        return CreatedAtAction(nameof(Obter), new { id = entidade.Id }, mapeador.ParaResposta(entidade));
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TResponse>> Atualizar(long id, TRequest requisicao, CancellationToken cancellationToken)
    {
        var entidade = await servico.AtualizarAsync(id, e => mapeador.Aplicar(requisicao, e), cancellationToken);
        return mapeador.ParaResposta(entidade);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(long id, CancellationToken cancellationToken)
    {
        await servico.RemoverAsync(id, cancellationToken);
        return NoContent();
    }
}
