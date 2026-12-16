using FactoryControll.Domain.Entities.Usuarios.Enums;

namespace FactoryControll.API.Features.Usuarios;

/// <summary>Não há campo de senha: o usuário define a própria senha pelo link enviado por e-mail.</summary>
public sealed record UsuarioRequest(string Nome, string Email, TipoUsuario TipoUsuario);

public sealed record UsuarioResponse(long Id, string Nome, string Email, TipoUsuario TipoUsuario, long? ColaboradorId);
