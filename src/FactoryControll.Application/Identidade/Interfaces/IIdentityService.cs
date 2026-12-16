using FactoryControll.Application.Identidade.Models;

namespace FactoryControll.Application.Identidade.Interfaces;

/// <summary>
/// Abstração do provedor de identidade (ASP.NET Core Identity, implementado na InfraData).
/// A Application nunca usa UserManager/RoleManager diretamente.
/// </summary>
public interface IIdentityService
{
    /// <summary>Valida as credenciais aplicando bloqueio por tentativas. Retorna null se inválidas ou bloqueadas.</summary>
    Task<UsuarioAutenticado?> AutenticarAsync(string email, string senha, CancellationToken cancellationToken);

    /// <summary>Cria o acesso (sem senha) vinculado ao usuário da aplicação. A senha é definida pelo convite.</summary>
    Task CriarAcessoAsync(long usuarioId, string email, string perfil, CancellationToken cancellationToken);

    Task AtualizarAcessoAsync(long usuarioId, string email, string perfil, CancellationToken cancellationToken);

    Task RemoverAcessoAsync(long usuarioId, CancellationToken cancellationToken);

    /// <summary>Token (seguro para URL) que permite definir/redefinir a senha. Null se o e-mail não existir.</summary>
    Task<string?> GerarTokenDefinicaoSenhaAsync(string email, CancellationToken cancellationToken);

    /// <summary>Define a senha a partir do token. Lança ValidacaoException se o token ou a senha forem inválidos.</summary>
    Task DefinirSenhaAsync(string email, string token, string novaSenha, CancellationToken cancellationToken);
}
