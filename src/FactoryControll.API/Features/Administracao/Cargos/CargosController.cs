using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Domain.Entities.Administracao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Administracao.Cargos;

[Route("api/cargos")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class CargosController(ICrudService<Cargo> servico, ICrudMapper<Cargo, CargoRequest, CargoResponse> mapper)
    : CrudController<Cargo, CargoRequest, CargoResponse>(servico, mapper);
