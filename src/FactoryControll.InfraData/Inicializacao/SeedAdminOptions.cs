namespace FactoryControll.InfraData.Inicializacao;

/// <summary>
/// Administrador inicial. Só é criado se Email e Senha forem informados (user-secrets/variáveis de ambiente).
/// Nunca versione credenciais reais.
/// </summary>
public sealed class SeedAdminOptions
{
    public const string Secao = "SeedAdmin";

    public string? Email { get; init; }

    public string? Senha { get; init; }
}
