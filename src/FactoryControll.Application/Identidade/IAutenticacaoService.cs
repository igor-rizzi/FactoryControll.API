namespace FactoryControll.Application.Identidade;

public interface IAutenticacaoService
{
    /// <summary>Retorna o token de acesso ou null quando as credenciais forem inválidas.</summary>
    Task<TokenAcesso?> EntrarAsync(string email, string senha, CancellationToken cancellationToken);
}
