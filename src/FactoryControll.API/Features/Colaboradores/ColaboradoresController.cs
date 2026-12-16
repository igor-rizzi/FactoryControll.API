using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Domain.Entities.Colaboradores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Colaboradores;

/// <summary>A regra específica (criar usuário + acesso + convite) está no ColaboradorService; o controller é o CRUD padrão.</summary>
[Route("api/colaboradores")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class ColaboradoresController(
    ICrudService<Colaborador> servico,
    ICrudMapper<Colaborador, ColaboradorRequest, ColaboradorResponse> mapper)
    : CrudController<Colaborador, ColaboradorRequest, ColaboradorResponse>(servico, mapper);
