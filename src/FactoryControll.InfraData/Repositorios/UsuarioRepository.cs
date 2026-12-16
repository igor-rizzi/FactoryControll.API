using FactoryControll.Application.Usuarios.Interfaces;
using FactoryControll.Domain.Entities.Usuarios;
using FactoryControll.InfraData.Contexto;
using Microsoft.EntityFrameworkCore;

namespace FactoryControll.InfraData.Repositorios;

internal sealed class UsuarioRepository(FactoryControllDbContext contexto) : Repository<Usuario>(contexto), IUsuarioRepository
{
    public Task<bool> ExisteComEmailAsync(string email, long? ignorarUsuarioId, CancellationToken cancellationToken)
    {
        var normalizado = email.Trim().ToLowerInvariant();
        return Conjunto.AnyAsync(u => u.Email == normalizado && u.Id != ignorarUsuarioId, cancellationToken);
    }

    public Task<Usuario?> ObterPorColaboradorIdAsync(long colaboradorId, CancellationToken cancellationToken) =>
        Conjunto.SingleOrDefaultAsync(u => u.ColaboradorId == colaboradorId, cancellationToken);
}
