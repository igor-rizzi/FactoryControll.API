using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FactoryControll.Infrastructure.Autenticacao.Models;

/// <summary>Configuração do JWT (seção "Jwt"). A chave vem de user-secrets/variável de ambiente, nunca do repositório.</summary>
public sealed class JwtOptions
{
    public const string Secao = "Jwt";

    /// <summary>Chave HMAC-SHA256: no mínimo 32 caracteres (256 bits).</summary>
    [Required, MinLength(32)]
    public string Chave { get; init; } = string.Empty;

    [Required]
    public string Emissor { get; init; } = string.Empty;

    [Required]
    public string Audiencia { get; init; } = string.Empty;

    [Range(1, 24 * 60)]
    public int ExpiracaoEmMinutos { get; init; } = 60;

    public SymmetricSecurityKey ObterChaveDeAssinatura() => new(Encoding.UTF8.GetBytes(Chave));
}
