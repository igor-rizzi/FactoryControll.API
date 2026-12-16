using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Domain.Entities.Usuarios;

namespace FactoryControll.Application.Usuarios.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<bool> ExisteComEmailAsync(string email, long? ignorarUsuarioId, CancellationToken cancellationToken);

    Task<Usuario?> ObterPorColaboradorIdAsync(long colaboradorId, CancellationToken cancellationToken);
}
