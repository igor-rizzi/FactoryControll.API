using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Application.Crud;
using FactoryControll.Domain.Entities.Colaboradores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Colaboradores;

/// <summary>A regra específica (criar usuário + acesso + convite) está no ColaboradorService; o controller é o CRUD padrão.</summary>
[Route("api/colaboradores")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class ColaboradoresController(
    ICrudService<Colaborador> servico,
    IMapeadorCrud<Colaborador, ColaboradorRequest, ColaboradorResponse> mapeador)
    : CrudController<Colaborador, ColaboradorRequest, ColaboradorResponse>(servico, mapeador);
