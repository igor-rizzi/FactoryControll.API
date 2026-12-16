using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Domain.Entities.Administracao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Administracao.TiposDespesa;

[Route("api/tipos-despesa")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class TiposDespesaController(
    ICrudService<TipoDespesa> servico,
    ICrudMapper<TipoDespesa, TipoDespesaRequest, TipoDespesaResponse> mapper)
    : CrudController<TipoDespesa, TipoDespesaRequest, TipoDespesaResponse>(servico, mapper);
