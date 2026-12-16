namespace FactoryControll.Application.Identidade.Interfaces;

public interface IRecuperacaoSenhaService
{
    /// <summary>Envia o link de redefinição se o e-mail existir. Nunca revela se o e-mail está cadastrado.</summary>
    Task SolicitarAsync(string email, CancellationToken cancellationToken);

    Task RedefinirAsync(string email, string token, string novaSenha, CancellationToken cancellationToken);
}
