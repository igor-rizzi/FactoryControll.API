namespace FactoryControll.Application.Identidade.Models;

/// <summary>Resultado de uma autenticação bem-sucedida: tudo o que precisa ir para o token.</summary>
public sealed record UsuarioAutenticado(
    string IdentityId,
    string Email,
    string Nome,
    long? UsuarioId,
    long? ColaboradorId,
    IReadOnlyCollection<string> Perfis,
    IReadOnlyCollection<string> Permissoes);
