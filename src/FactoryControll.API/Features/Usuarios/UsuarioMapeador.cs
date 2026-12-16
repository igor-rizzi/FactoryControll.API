using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Domain.Entities.Usuarios;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.API.Features.Usuarios;

internal sealed class UsuarioMapeador : IMapeadorCrud<Usuario, UsuarioRequest, UsuarioResponse>, ISingletonDependency
{
    public UsuarioResponse ParaResposta(Usuario u) => new(u.Id, u.Nome, u.Email, u.TipoUsuario, u.ColaboradorId);

    public Usuario Criar(UsuarioRequest r) => new(r.Nome, r.Email, r.TipoUsuario);

    public void Aplicar(UsuarioRequest r, Usuario u) => u.Atualizar(r.Nome, r.Email, r.TipoUsuario);
}
