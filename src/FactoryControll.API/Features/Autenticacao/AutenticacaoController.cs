using FactoryControll.API.Configuracao;
using FactoryControll.Application.Identidade.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FactoryControll.API.Features.Autenticacao;

[ApiController]
[Route("api/autenticacao")]
[AllowAnonymous]
[EnableRateLimiting(LimiteDeRequisicoesOptions.PoliticaAutenticacao)]
public sealed class AutenticacaoController(
    IAutenticacaoService autenticacao,
    IRecuperacaoSenhaService recuperacaoSenha) : ControllerBase
{
    /// <summary>Troca e-mail e senha por um JWT. Após 5 tentativas erradas a conta fica bloqueada por 15 minutos.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest requisicao, CancellationToken cancellationToken)
    {
        var token = await autenticacao.EntrarAsync(requisicao.Email, requisicao.Senha, cancellationToken);

        // Mesma resposta para e-mail inexistente, senha errada e conta bloqueada: não ajuda quem tenta adivinhar.
        return token is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "E-mail ou senha inválidos.")
            : new LoginResponse(token.Token, token.ExpiraEm);
    }

    /// <summary>Envia o link de redefinição. Responde 202 mesmo se o e-mail não existir (não revela contas).</summary>
    [HttpPost("recuperar-senha")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RecuperarSenha(RecuperarSenhaRequest requisicao, CancellationToken cancellationToken)
    {
        await recuperacaoSenha.SolicitarAsync(requisicao.Email, cancellationToken);
        return Accepted();
    }

    /// <summary>Define a senha a partir do link do e-mail (convite de primeiro acesso ou recuperação).</summary>
    [HttpPost("redefinir-senha")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RedefinirSenha(RedefinirSenhaRequest requisicao, CancellationToken cancellationToken)
    {
        await recuperacaoSenha.RedefinirAsync(requisicao.Email, requisicao.Token, requisicao.NovaSenha, cancellationToken);
        return NoContent();
    }
}
