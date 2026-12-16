namespace FactoryControll.Application.Identidade.Interfaces;

/// <summary>E-mails de acesso (convite e recuperação de senha) com link para o usuário definir a própria senha.</summary>
public interface INotificacaoAcessoService
{
    Task EnviarConviteAsync(string nome, string email, CancellationToken cancellationToken);

    Task EnviarRecuperacaoSenhaAsync(string email, CancellationToken cancellationToken);
}
