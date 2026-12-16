using FactoryControll.Domain.Entities.Usuarios;
using Microsoft.AspNetCore.Identity;

namespace FactoryControll.InfraData.Identidade;

/// <summary>
/// Conta de acesso (login/senha/bloqueio) do ASP.NET Core Identity. Vinculada 1:1 ao <see cref="Usuario"/> da aplicação.
/// O administrador criado pelo seed não tem Usuario vinculado.
/// </summary>
public sealed class UsuarioIdentity : IdentityUser
{
    public long? UsuarioAppId { get; set; }

    public Usuario? UsuarioApp { get; set; }
}
