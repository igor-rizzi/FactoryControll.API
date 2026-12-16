using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Domain.Entities.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Usuarios;

[Route("api/usuarios")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class UsuariosController(
    ICrudService<Usuario> servico,
    ICrudMapper<Usuario, UsuarioRequest, UsuarioResponse> mapper)
    : CrudController<Usuario, UsuarioRequest, UsuarioResponse>(servico, mapper);
