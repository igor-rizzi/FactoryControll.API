using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Application.Crud;
using FactoryControll.Domain.Entities.Administracao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Administracao.TiposDespesa;

[Route("api/tipos-despesa")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class TiposDespesaController(
    ICrudService<TipoDespesa> servico,
    IMapeadorCrud<TipoDespesa, TipoDespesaRequest, TipoDespesaResponse> mapeador)
    : CrudController<TipoDespesa, TipoDespesaRequest, TipoDespesaResponse>(servico, mapeador);
