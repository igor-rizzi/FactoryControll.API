using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Crud.Services;
using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.Application.Usuarios.Interfaces;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.Domain.Entities.Usuarios;
using FactoryControll.Domain.Entities.Usuarios.Enums;

namespace FactoryControll.Application.Colaboradores.Services;

/// <summary>
/// Especialização do CRUD de colaboradores. Ao cadastrar, cria na MESMA transação o usuário da aplicação
/// e o acesso no Identity, e depois envia o convite. Ao alterar nome/e-mail, sincroniza o usuário e o login;
/// ao remover, remove também o usuário e o acesso.
/// </summary>
public sealed class ColaboradorService(
    IRepository<Colaborador> colaboradores,
    IRepository<Cargo> cargos,
    IRepository<Funcao> funcoes,
    IUsuarioRepository usuarios,
    IUnitOfWork unitOfWork,
    IIdentityService identity,
    INotificacaoAcessoService notificacoes) : CrudService<Colaborador>(colaboradores, unitOfWork)
{
    public override async Task<Colaborador> InserirAsync(Colaborador colaborador, CancellationToken cancellationToken)
    {
        await UnitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            await base.InserirAsync(colaborador, ct);

            var usuario = new Usuario(colaborador.Nome, colaborador.Email, TipoUsuario.Colaborador, colaborador.Id);
            usuarios.Adicionar(usuario);
            await UnitOfWork.SalvarAlteracoesAsync(ct);

            await identity.CriarAcessoAsync(usuario.Id, usuario.Email, Perfis.Colaborador, ct);
            return usuario;
        }, cancellationToken);

        await notificacoes.EnviarConviteAsync(colaborador.Nome, colaborador.Email, cancellationToken);
        return colaborador;
    }

    public override Task<Colaborador> AtualizarAsync(long id, Action<Colaborador> aplicarAlteracoes, CancellationToken cancellationToken) =>
        UnitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            var colaborador = await base.AtualizarAsync(id, aplicarAlteracoes, ct);

            var usuario = await usuarios.ObterPorColaboradorIdAsync(colaborador.Id, ct);
            if (usuario is not null && (usuario.Email != colaborador.Email || usuario.Nome != colaborador.Nome))
            {
                usuario.Atualizar(colaborador.Nome, colaborador.Email, usuario.TipoUsuario);
                await UnitOfWork.SalvarAlteracoesAsync(ct);
                await identity.AtualizarAcessoAsync(usuario.Id, usuario.Email, Perfis.DoTipoUsuario(usuario.TipoUsuario), ct);
            }

            return colaborador;
        }, cancellationToken);

    /// <summary>
    /// Remove o colaborador junto com o usuário e o acesso vinculados. Se houver reembolsos, a FK impede a remoção
    /// e a transação inteira é desfeita (409).
    /// </summary>
    public override Task RemoverAsync(long id, CancellationToken cancellationToken) =>
        UnitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            var usuario = await usuarios.ObterPorColaboradorIdAsync(id, ct);
            if (usuario is not null)
            {
                await identity.RemoverAcessoAsync(usuario.Id, ct);
                usuarios.Remover(usuario);
            }

            await base.RemoverAsync(id, ct);
            return true;
        }, cancellationToken);

    protected override async Task ValidarAntesDeSalvarAsync(Colaborador colaborador, CancellationToken cancellationToken)
    {
        var erros = new Dictionary<string, string[]>();

        if (!await cargos.ExisteAsync(colaborador.CargoId, cancellationToken))
            erros["cargoId"] = ["Cargo não encontrado."];

        if (!await funcoes.ExisteAsync(colaborador.FuncaoId, cancellationToken))
            erros["funcaoId"] = ["Função não encontrada."];

        if (erros.Count > 0)
            throw new ValidacaoException(erros);

        // O e-mail do colaborador também é o login: não pode pertencer a outro usuário.
        var usuarioVinculado = colaborador.Id == 0 ? null : await usuarios.ObterPorColaboradorIdAsync(colaborador.Id, cancellationToken);
        if (await usuarios.ExisteComEmailAsync(colaborador.Email, usuarioVinculado?.Id, cancellationToken))
            throw new ConflitoException("Já existe um usuário com este e-mail.");
    }
}
