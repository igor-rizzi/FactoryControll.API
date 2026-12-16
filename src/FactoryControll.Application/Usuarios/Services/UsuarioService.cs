using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Crud.Services;
using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.Application.Usuarios.Interfaces;
using FactoryControll.Domain.Entities.Usuarios;

namespace FactoryControll.Application.Usuarios.Services;

/// <summary>
/// Especialização do CRUD de usuários: mantém o acesso no Identity sincronizado com o cadastro,
/// sempre dentro de uma transação, e envia o convite para o usuário definir a própria senha.
/// </summary>
public sealed class UsuarioService(
    IUsuarioRepository usuarios,
    IUnitOfWork unitOfWork,
    IIdentityService identity,
    INotificacaoAcessoService notificacoes) : CrudService<Usuario>(usuarios, unitOfWork)
{
    public override async Task<Usuario> InserirAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        await UnitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            await base.InserirAsync(usuario, ct);
            await identity.CriarAcessoAsync(usuario.Id, usuario.Email, Perfis.DoTipoUsuario(usuario.TipoUsuario), ct);
            return usuario;
        }, cancellationToken);

        await notificacoes.EnviarConviteAsync(usuario.Nome, usuario.Email, cancellationToken);
        return usuario;
    }

    public override Task<Usuario> AtualizarAsync(long id, Action<Usuario> aplicarAlteracoes, CancellationToken cancellationToken) =>
        UnitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            var usuario = await base.AtualizarAsync(id, aplicarAlteracoes, ct);
            await identity.AtualizarAcessoAsync(usuario.Id, usuario.Email, Perfis.DoTipoUsuario(usuario.TipoUsuario), ct);
            return usuario;
        }, cancellationToken);

    public override Task RemoverAsync(long id, CancellationToken cancellationToken) =>
        UnitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            await identity.RemoverAcessoAsync(id, ct);
            await base.RemoverAsync(id, ct);
            return true;
        }, cancellationToken);

    protected override async Task ValidarAntesDeSalvarAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        long? ignorar = usuario.Id == 0 ? null : usuario.Id;

        if (await usuarios.ExisteComEmailAsync(usuario.Email, ignorar, cancellationToken))
            throw new ConflitoException("Já existe um usuário com este e-mail.");
    }
}
