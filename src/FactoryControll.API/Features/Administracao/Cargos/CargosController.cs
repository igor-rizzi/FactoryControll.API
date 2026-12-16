using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Application.Crud;
using FactoryControll.Domain.Entities.Administracao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Administracao.Cargos;

[Route("api/cargos")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class CargosController(ICrudService<Cargo> servico, IMapeadorCrud<Cargo, CargoRequest, CargoResponse> mapeador)
    : CrudController<Cargo, CargoRequest, CargoResponse>(servico, mapeador);
