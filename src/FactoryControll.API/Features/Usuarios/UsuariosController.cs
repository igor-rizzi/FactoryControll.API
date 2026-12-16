using FactoryControll.API.Common.Controllers;
using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.Application.Crud;
using FactoryControll.Domain.Entities.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Features.Usuarios;

[Route("api/usuarios")]
[Authorize(Policy = Permissoes.AcessoTotal)]
public sealed class UsuariosController(
    ICrudService<Usuario> servico,
    IMapeadorCrud<Usuario, UsuarioRequest, UsuarioResponse> mapeador)
    : CrudController<Usuario, UsuarioRequest, UsuarioResponse>(servico, mapeador);
