using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Application.Crud;
using FactoryControll.Domain.Entities.Administracao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Administracao.Funcoes;

[Route("api/funcoes")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class FuncoesController(ICrudService<Funcao> servico, IMapeadorCrud<Funcao, FuncaoRequest, FuncaoResponse> mapeador)
    : CrudController<Funcao, FuncaoRequest, FuncaoResponse>(servico, mapeador);
