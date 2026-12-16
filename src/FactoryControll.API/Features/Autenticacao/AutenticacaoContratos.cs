namespace FactoryControll.API.Features.Autenticacao;

public sealed record LoginRequest(string Email, string Senha);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiraEm, string Tipo = "Bearer");

public sealed record RecuperarSenhaRequest(string Email);

/// <summary>Email e Token vêm do link enviado por e-mail (convite ou recuperação de senha).</summary>
public sealed record RedefinirSenhaRequest(string Email, string Token, string NovaSenha, string ConfirmacaoNovaSenha);
