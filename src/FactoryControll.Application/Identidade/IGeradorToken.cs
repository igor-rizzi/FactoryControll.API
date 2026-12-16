namespace FactoryControll.Application.Identidade;

/// <summary>Emite o token de acesso (JWT) para um usuário autenticado. Implementado na Infrastructure.</summary>
public interface IGeradorToken
{
    TokenAcesso Gerar(UsuarioAutenticado usuario);
}
