using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Domain.Entities.Administracao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Administracao.Funcoes;

[Route("api/funcoes")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class FuncoesController(ICrudService<Funcao> servico, ICrudMapper<Funcao, FuncaoRequest, FuncaoResponse> mapper)
    : CrudController<Funcao, FuncaoRequest, FuncaoResponse>(servico, mapper);
