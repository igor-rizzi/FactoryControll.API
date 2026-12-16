using System.Security.Claims;
using FactoryControll.Application.Common.Autorizacao;
using FactoryControll.InfraData.Contexto;
using FactoryControll.InfraData.Identidade;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FactoryControll.InfraData.Inicializacao;

public static class InicializadorBancoDeDados
{
    /// <summary>
    /// Aplica migrations (se configurado) e sincroniza os dados de referência: perfis, permissões e administrador inicial.
    /// Idempotente: pode rodar a cada inicialização.
    /// </summary>
    public static async Task InicializarBancoDeDadosAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var escopo = services.CreateAsyncScope();
        var provedor = escopo.ServiceProvider;

        if (provedor.GetRequiredService<IOptions<BancoDeDadosOptions>>().Value.AplicarMigrationsNaInicializacao)
            await provedor.GetRequiredService<FactoryControllDbContext>().Database.MigrateAsync(cancellationToken);

        await SincronizarPerfisEPermissoesAsync(provedor.GetRequiredService<RoleManager<IdentityRole>>());
        await GarantirAdministradorAsync(
            provedor.GetRequiredService<UserManager<UsuarioIdentity>>(),
            provedor.GetRequiredService<IOptions<SeedAdminOptions>>().Value);
    }

    /// <summary>O banco passa a refletir exatamente <see cref="Permissoes.PorPerfil"/> (inclusive remoções).</summary>
    private static async Task SincronizarPerfisEPermissoesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var (nomePerfil, permissoesDesejadas) in Permissoes.PorPerfil)
        {
            var perfil = await roleManager.FindByNameAsync(nomePerfil);
            if (perfil is null)
            {
                perfil = new IdentityRole(nomePerfil);
                Garantir(await roleManager.CreateAsync(perfil));
            }

            var atuais = await roleManager.GetClaimsAsync(perfil);

            // Remove permissões que saíram do mapa e claims legadas (ex.: tipo "Permissao" com P maiúsculo).
            var obsoletas = atuais.Where(c =>
                string.Equals(c.Type, TiposDeClaim.Permissao, StringComparison.OrdinalIgnoreCase)
                && (c.Type != TiposDeClaim.Permissao || !permissoesDesejadas.Contains(c.Value)));

            foreach (var claim in obsoletas.ToList())
                Garantir(await roleManager.RemoveClaimAsync(perfil, claim));

            foreach (var permissao in permissoesDesejadas.Where(p => !atuais.Any(c => c.Type == TiposDeClaim.Permissao && c.Value == p)))
                Garantir(await roleManager.AddClaimAsync(perfil, new Claim(TiposDeClaim.Permissao, permissao)));
        }
    }

    private static async Task GarantirAdministradorAsync(UserManager<UsuarioIdentity> userManager, SeedAdminOptions opcoes)
    {
        if (string.IsNullOrWhiteSpace(opcoes.Email) || string.IsNullOrWhiteSpace(opcoes.Senha))
            return;

        var admin = await userManager.FindByEmailAsync(opcoes.Email);
        if (admin is null)
        {
            admin = new UsuarioIdentity { UserName = opcoes.Email, Email = opcoes.Email, EmailConfirmed = true };
            Garantir(await userManager.CreateAsync(admin, opcoes.Senha));
        }

        if (!await userManager.IsInRoleAsync(admin, Perfis.Administrador))
            Garantir(await userManager.AddToRoleAsync(admin, Perfis.Administrador));
    }

    private static void Garantir(IdentityResult resultado)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException(
                "Falha ao inicializar dados de identidade: " + string.Join("; ", resultado.Errors.Select(e => e.Description)));
    }
}
