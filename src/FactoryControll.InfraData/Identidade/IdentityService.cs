using System.Text;
using FactoryControll.Application.Common.Constantes;
using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Application.Identidade.Interfaces;
using FactoryControll.Application.Identidade.Models;
using FactoryControll.Domain.Entities.Usuarios;
using FactoryControll.InfraData.Contexto;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace FactoryControll.InfraData.Identidade;

/// <summary>
/// Implementação de <see cref="IIdentityService"/> sobre o ASP.NET Core Identity.
/// Compartilha o DbContext (scoped) com os repositórios, por isso participa das transações do IUnitOfWork.
/// </summary>
internal sealed class IdentityService(
    UserManager<UsuarioIdentity> userManager,
    FactoryControllDbContext contexto) : IIdentityService, IScopedDependency
{
    private static readonly string[] CodigosDeDuplicidade = [nameof(IdentityErrorDescriber.DuplicateEmail), nameof(IdentityErrorDescriber.DuplicateUserName)];

    public async Task<UsuarioAutenticado?> AutenticarAsync(string email, string senha, CancellationToken cancellationToken)
    {
        var conta = await userManager.FindByEmailAsync(email);
        if (conta is null || await userManager.IsLockedOutAsync(conta))
            return null;

        if (!await userManager.CheckPasswordAsync(conta, senha))
        {
            await userManager.AccessFailedAsync(conta);
            return null;
        }

        await userManager.ResetAccessFailedCountAsync(conta);

        var perfis = await userManager.GetRolesAsync(conta);
        var permissoes = await (
                from perfilDoUsuario in contexto.UserRoles
                join claim in contexto.RoleClaims on perfilDoUsuario.RoleId equals claim.RoleId
                where perfilDoUsuario.UserId == conta.Id && claim.ClaimType == TiposDeClaim.Permissao
                select claim.ClaimValue!)
            .Distinct()
            .ToListAsync(cancellationToken);

        var usuarioApp = conta.UsuarioAppId is null
            ? null
            : await contexto.Set<Usuario>().AsNoTracking()
                .Where(u => u.Id == conta.UsuarioAppId)
                .Select(u => new { u.Nome, u.ColaboradorId })
                .SingleOrDefaultAsync(cancellationToken);

        return new UsuarioAutenticado(
            conta.Id,
            conta.Email!,
            usuarioApp?.Nome ?? conta.Email!,
            conta.UsuarioAppId,
            usuarioApp?.ColaboradorId,
            [.. perfis],
            permissoes);
    }

    public async Task CriarAcessoAsync(long usuarioId, string email, string perfil, CancellationToken cancellationToken)
    {
        // Sem senha: o usuário define a própria senha pelo link do convite.
        var conta = new UsuarioIdentity { UserName = email, Email = email, UsuarioAppId = usuarioId };

        GarantirSucesso(await userManager.CreateAsync(conta));
        GarantirSucesso(await userManager.AddToRoleAsync(conta, perfil));
    }

    public async Task AtualizarAcessoAsync(long usuarioId, string email, string perfil, CancellationToken cancellationToken)
    {
        var conta = await ObterPorUsuarioAsync(usuarioId, cancellationToken);
        if (conta is null)
        {
            await CriarAcessoAsync(usuarioId, email, perfil, cancellationToken);
            return;
        }

        if (!string.Equals(conta.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            GarantirSucesso(await userManager.SetEmailAsync(conta, email));
            GarantirSucesso(await userManager.SetUserNameAsync(conta, email));
        }

        var perfisAtuais = await userManager.GetRolesAsync(conta);
        if (perfisAtuais.Count != 1 || perfisAtuais[0] != perfil)
        {
            GarantirSucesso(await userManager.RemoveFromRolesAsync(conta, perfisAtuais));
            GarantirSucesso(await userManager.AddToRoleAsync(conta, perfil));
        }
    }

    public async Task RemoverAcessoAsync(long usuarioId, CancellationToken cancellationToken)
    {
        var conta = await ObterPorUsuarioAsync(usuarioId, cancellationToken);
        if (conta is not null)
            GarantirSucesso(await userManager.DeleteAsync(conta));
    }

    public async Task<string?> GerarTokenDefinicaoSenhaAsync(string email, CancellationToken cancellationToken)
    {
        var conta = await userManager.FindByEmailAsync(email);
        if (conta is null)
            return null;

        var token = await userManager.GeneratePasswordResetTokenAsync(conta);
        return WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
    }

    public async Task DefinirSenhaAsync(string email, string token, string novaSenha, CancellationToken cancellationToken)
    {
        // Mesma resposta para e-mail inexistente e token inválido: não revela quais e-mails têm conta.
        var conta = await userManager.FindByEmailAsync(email)
            ?? throw new ValidacaoException("token", new MensagensIdentityPtBr().InvalidToken().Description);

        var resultado = await userManager.ResetPasswordAsync(conta, DecodificarToken(token), novaSenha);
        if (!resultado.Succeeded)
        {
            var campo = resultado.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)) ? "token" : "novaSenha";
            throw new ValidacaoException(campo, string.Join(" ", resultado.Errors.Select(e => e.Description)));
        }

        // O link chegou pelo e-mail: o endereço está confirmado. Definir a senha também desbloqueia a conta.
        conta.EmailConfirmed = true;
        await userManager.SetLockoutEndDateAsync(conta, null);
        await userManager.ResetAccessFailedCountAsync(conta);
    }

    private Task<UsuarioIdentity?> ObterPorUsuarioAsync(long usuarioId, CancellationToken cancellationToken) =>
        userManager.Users.SingleOrDefaultAsync(u => u.UsuarioAppId == usuarioId, cancellationToken);

    private static string DecodificarToken(string token)
    {
        try
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        }
        catch (FormatException)
        {
            return string.Empty; // ResetPasswordAsync devolverá InvalidToken.
        }
    }

    private static void GarantirSucesso(IdentityResult resultado)
    {
        if (resultado.Succeeded)
            return;

        var mensagem = string.Join(" ", resultado.Errors.Select(e => e.Description));

        if (resultado.Errors.Any(e => CodigosDeDuplicidade.Contains(e.Code)))
            throw new ConflitoException(mensagem);

        throw new ValidacaoException("email", mensagem);
    }
}
